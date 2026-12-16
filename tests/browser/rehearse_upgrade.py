"""Rehearse V9 -> RC3 -> RC3 restart -> V9 snapshot recovery on fictional data.

Use only fresh dotnet publish directories. Requires Python 3, Playwright Chromium,
OpenSSL and .NET 10. No URLs, external credentials or existing data are inputs.
"""
import argparse
import os
import re
import secrets
import shutil
import sqlite3
import subprocess
import tempfile
from contextlib import closing, contextmanager
from datetime import date
from pathlib import Path
from queue import Queue
from threading import Thread
from uuid import UUID

from playwright.sync_api import expect, sync_playwright


def validate(build):
    if (build.is_symlink() or not (build / "BudgetFlow.Web.dll").is_file()
            or any(p.is_symlink() or not (p.is_file() or p.is_dir())
                   or p.name.lower() in {"app_data", ".env", "appsettings.production.json"}
                   or p.suffix.lower() in {".pem", ".pfx", ".key", ".sqlite", ".sqlite3", ".bak"}
                   or ".db" in p.name.lower() for p in build.rglob("*"))):
        raise ValueError("Supply only clean V9 and RC3 publish directories")


@contextmanager
def serve(app, invitation):
    root = app.parent
    env = dict(PATH=os.environ["PATH"], HOME=str(root),
               BudgetFlow__OnlineMode="true", BudgetFlow__BehindLocalProxy="false",
               BudgetFlow__InvitationCode=invitation,
               ASPNETCORE_ENVIRONMENT="Production", ASPNETCORE_URLS="https://127.0.0.1:0",
               Kestrel__Certificates__Default__Path=str(root / "cert.pem"),
               Kestrel__Certificates__Default__KeyPath=str(root / "key.pem"),
               **{"Logging__LogLevel__Microsoft.Hosting.Lifetime": "Information"})
    if "DOTNET_ROOT" in os.environ:
        env["DOTNET_ROOT"] = os.environ["DOTNET_ROOT"]
    with subprocess.Popen(["dotnet", "BudgetFlow.Web.dll"], cwd=app, env=env,
                          stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True) as server:
        urls = Queue()

        def drain():
            for line in server.stdout:
                match = re.search(r"Now listening on: (https://127\.0\.0\.1:\d+)", line)
                if match:
                    urls.put(match[1])
            urls.put(None)

        thread = Thread(target=drain, daemon=True)
        thread.start()
        try:
            url = urls.get(timeout=30)
            assert url
            yield url
        finally:
            server.terminate()
            try:
                server.wait(timeout=15)
            except subprocess.TimeoutExpired:
                server.kill()
                raise
            thread.join(timeout=3)
            assert server.returncode == 0


def database(path):
    return closing(sqlite3.connect(path.as_uri() + "?mode=ro", uri=True))


def migrations(db):
    assert db.execute("PRAGMA integrity_check").fetchall() == [("ok",)]
    assert not db.execute("PRAGMA foreign_key_check").fetchall()
    return [row[0] for row in db.execute(
        'SELECT MigrationId FROM "__EFMigrationsHistory" ORDER BY MigrationId')]


def verify(data, records, current, migrated):
    """Check all three databases, including any not yet visited after a switch."""
    with database(data / "accounts.db") as db:
        history = ["20261210182447_CreateAccounts"]
        if current:
            history.append("20261216215000_AddPendingAccountCleanups")
            assert not db.execute("SELECT 1 FROM PendingAccountCleanups").fetchall()
        assert migrations(db) == history
        ids = dict(db.execute("SELECT UserName, Id FROM AspNetUsers"))
        assert set(ids) == {row[0] for row in records}
    users = data / "users"
    assert len(list(users.glob("*.db"))) == len(records)
    for i, (user, _, description, cents, limit) in enumerate(records):
        with database(users / (UUID(ids[user]).hex + ".db")) as db:
            history = ["20261128141231_InitialCreate", "20261210145809_AddSavingsGoals"]
            if i < migrated:
                history.append("20261216214900_ValidateFinancialWrites")
            assert migrations(db) == history
            count = db.execute("SELECT COUNT(*) FROM sqlite_master "
                               "WHERE type='trigger' AND name LIKE 'Validate_%'").fetchone()[0]
            assert count == (9 if i < migrated else 0)
            assert db.execute("SELECT Description, AmountCents, CategoryId FROM Transactions"
                              ).fetchall() == [(description, cents, 5)]
            assert db.execute("SELECT LimitCents, CategoryId FROM Budgets"
                              ).fetchall() == [(limit * 100, None)]
    return ids


def visit(browser, url, row, other, invitation=None):
    user, password, description, cents, limit = row
    with browser.new_context(base_url=url, locale="de-DE", reduced_motion="reduce",
                             ignore_https_errors=True) as context:
        context.route("**/*", lambda route: route.continue_()
                      if route.request.url.startswith(url + "/") else route.abort())
        page = context.new_page()
        page.set_default_timeout(10000)
        if invitation:
            page.goto("/Account/Register")
            for field, value in [("username", user), ("password", password),
                                 ("confirmation", password), ("invitation", invitation)]:
                page.fill("#" + field, value)
            page.click(".bf-auth-form button[type=submit]")
            page.wait_for_url("**/Account/Login")
        else:
            page.goto("/Account/Login")
        page.fill("#username", user)
        page.fill("#password", password)
        page.click(".bf-auth-form button[type=submit]")
        page.wait_for_url(url + "/")
        if invitation:
            page.goto("/Transactions?mode=new")
            page.fill("#AmountText", f"{cents // 100},{cents % 100:02d}")
            page.fill("#DateText", date.today().strftime("%d.%m.%Y"))
            page.select_option("#CategoryId", "5")
            page.fill("#Description", description)
            page.click(".bf-transaction-form button[type=submit]")
            expect(page.locator(".bf-evo-tx-item")).to_have_count(1)
            page.goto("/Budgets")
            page.locator('[data-bs-target="#budgetForm"]').first.click()
            page.fill("#LimitText", str(limit))
            page.click("#budgetForm button[type=submit]")
            expect(page.locator(".bf-premium-budget-remaining")).to_be_visible()
        page.goto("/")
        expect(page.locator(".bf-recent-row")).to_have_count(1)
        expect(page.locator(".bf-recent-row")).to_contain_text(description)
        assert other[2] not in page.content()
        page.goto("/Budgets")
        remainder = limit * 100 - cents
        expect(page.locator(".bf-premium-budget-remaining strong")).to_contain_text(
            f"{remainder // 100},{remainder % 100:02d}")


def rehearse(root, browser, v9, rc3):
    subprocess.run(["openssl", "req", "-x509", "-newkey", "rsa:2048", "-nodes", "-days", "1",
                    "-subj", "/CN=localhost", "-keyout", "key.pem", "-out", "cert.pem"],
                   cwd=root, check=True, stderr=subprocess.DEVNULL)
    code = secrets.token_hex(12)
    records = [("Probe" + secrets.token_hex(4), secrets.token_hex(12) + "0Aa!",
                secrets.token_hex(8), cents, limit) for cents, limit in [(1234, 250), (5678, 400)]]
    old = shutil.copytree(v9, root / "old")
    with serve(old, code) as url:
        for i, row in enumerate(records):
            visit(browser, url, row, records[1-i], code)
        visit(browser, url, records[0], records[1])
        ids = verify(old / "App_Data", records, False, 0)
    snapshot = shutil.copytree(old / "App_Data", root / "offline")
    print("V9: two users, isolated transactions and budgets, offline snapshot OK", flush=True)

    current = shutil.copytree(rc3, root / "current")
    data = shutil.copytree(snapshot, current / "App_Data")
    for start in range(2):
        with serve(current, code) as url:
            assert verify(data, records, True, 2 if start else 0) == ids
            for i, row in enumerate(records):
                visit(browser, url, row, records[1-i])
                assert verify(data, records, True, 2 if start else i + 1) == ids
        print("RC3 restart: login, values, isolation and integrity OK" if start else
              "RC3: account migration, empty queue, two lazy financial migrations, triggers OK",
              flush=True)

    restored = shutil.copytree(v9, root / "restored")
    data = shutil.copytree(snapshot, restored / "App_Data")
    with serve(restored, code) as url:
        for i, row in enumerate(records):
            visit(browser, url, row, records[1-i])
        assert verify(data, records, False, 0) == ids
    print("V9 restored from offline synthetic snapshot: login, values, isolation and integrity OK")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("v9", type=Path)
    parser.add_argument("rc3", type=Path)
    args = parser.parse_args()
    if not __debug__:
        parser.error("Use Python without -O")
    validate(args.v9)
    validate(args.rc3)
    try:
        with tempfile.TemporaryDirectory() as work, sync_playwright() as pw:
            with pw.chromium.launch() as browser:
                rehearse(Path(work).resolve(), browser, args.v9, args.rc3)
    except Exception as error:
        # Keep browser traces, form values and temporary account identifiers out of logs.
        import traceback
        lines = [str(step.lineno) for step in traceback.extract_tb(error.__traceback__)
                 if Path(step.filename).resolve() == Path(__file__).resolve()]
        raise SystemExit(f"FAILED {type(error).__name__} at script lines {','.join(lines)}") from None
