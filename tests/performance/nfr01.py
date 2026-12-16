"""Measure NFR-01 in a disposable copy of a clean BudgetFlow release publish.

python3 -B tests/performance/nfr01.py /path/to/publish > Performance_RC2.tsv
Requires Python 3, dotnet and openssl. No remote endpoints or existing databases.
"""
import argparse
import csv
import html
import http.client
import os
import re
import shutil
import sqlite3
import ssl
import subprocess
import sys
import tempfile
import time
from collections import deque
from contextlib import closing, contextmanager
from pathlib import Path
from threading import Thread

PAGES = {
    "Transaktionen": "/Transactions",
    "Monat": "/Reports?Year=2026&Month=12&ViewMode=table",
    "Jahr": "/Reports?Year=2026&Month=0&ViewMode=table",
    "Budgets": "/Budgets?MonthText=12.2026",
}
LIMIT_NS = 2_000_000_000


def seed(database):
    """Populate only the migrated, empty database in our temporary folder."""
    categories = [1, 4, 5, 6, 7]
    rows = [(13017 if i % 5 == 0 else 2104,
             f"2026-{i % 12 + 1:02d}-{i // 12 % 28 + 1:02d}",
             categories[i % 5], f"NFR01-{i + 1:04d}") for i in range(1000)]
    with closing(sqlite3.connect(database)) as db:
        db.execute("PRAGMA foreign_keys=ON")
        with db:
            db.executemany("INSERT INTO Transactions (AmountCents, Date, CategoryId, Description)"
                           " VALUES (?, ?, ?, ?)", rows)
            db.executemany("INSERT INTO Budgets (Month, LimitCents, CategoryId)"
                           " VALUES ('2026-12-01', ?, ?)",
                           [(180000, None), (40000, 4), (41000, 5), (42000, 6), (43000, 7)])
        counts = db.execute("SELECT (SELECT COUNT(*) FROM Transactions),"
                            " (SELECT COUNT(*) FROM Budgets)").fetchone()
        if (counts != (1000, 5) or db.execute("PRAGMA foreign_key_check").fetchall()
                or db.execute("PRAGMA integrity_check").fetchall() != [("ok",)]):
            raise RuntimeError("Unexpected database state")


@contextmanager
def serve(root):
    env = dict(PATH=os.environ["PATH"], HOME=str(root), ASPNETCORE_ENVIRONMENT="Production",
               ASPNETCORE_URLS="https://127.0.0.1:0", BudgetFlow__OnlineMode="false",
               Kestrel__Certificates__Default__Path=str(root / "cert.pem"),
               Kestrel__Certificates__Default__KeyPath=str(root / "key.pem"),
               **{"Logging__LogLevel__Microsoft.Hosting.Lifetime": "Information"})
    if "DOTNET_ROOT" in os.environ:
        env["DOTNET_ROOT"] = os.environ["DOTNET_ROOT"]
    with subprocess.Popen(["dotnet", "BudgetFlow.Web.dll"], cwd=root / "app", env=env,
                          stdout=subprocess.PIPE, text=True) as server:
        try:
            for line in server.stdout:
                match = re.search(r"Now listening on: https://127\.0\.0\.1:(\d+)", line)
                if match:
                    Thread(target=deque, args=(server.stdout, 0), daemon=True).start()
                    yield int(match[1])
                    return
            raise RuntimeError("No loopback listener")
        finally:
            server.terminate()
            try:
                server.wait(timeout=10)
            except subprocess.TimeoutExpired:
                server.kill()


def check_content(page, body):
    # Reject a fast error page, wrong period, empty query or truncated list.
    if b"</html>" not in body:
        raise RuntimeError(f"{page}: incomplete page")
    if page == "Transaktionen":
        valid = set(re.findall(rb"NFR01-([0-9]{4})", body)) == {
            f"{i:04d}".encode() for i in range(1, 1001)}
    else:
        text = html.unescape(body.decode())
        if page == "Budgets":
            amounts = ("1.800,00", "1.388,64", "400,00", "410,00", "420,00", "430,00")
            valid = all(re.search(r"(?<![\d.])" + re.escape(value) + r"\s*€", text)
                        for value in amounts)
        else:
            expected = (["2.212,89", "1.388,64", "824,25"] if page == "Monat"
                        else ["26.034,00", "16.832,00", "9.202,00"])
            valid = re.findall(r'class="bf-report-kpi-amount">\s*([\d.,]+)\s*€', text) == expected
    if not valid:
        raise RuntimeError(f"{page}: unexpected data")


def measure(port, context):
    out = csv.writer(sys.stdout, delimiter="\t", lineterminator="\n")
    out.writerow(["Seite", "Pfad", "Phase", "Lauf", "HTTP", "Bytes", "Inhalt", "Dauer_ms", "NFR-01"])
    violations = 0
    for run in range(11):
        for page, path in PAGES.items():
            # Each request uses a new TCP/TLS connection. No redirects or proxies.
            with closing(http.client.HTTPSConnection("127.0.0.1", port, context=context,
                                                     timeout=20)) as client:
                start = time.perf_counter_ns()
                client.request("GET", path)
                response = client.getresponse()
                body = response.read()
                elapsed = time.perf_counter_ns() - start
            if response.status != 200:
                raise RuntimeError(f"{page}: HTTP {response.status}")
            check_content(page, body)
            violations += int(bool(run) and elapsed > LIMIT_NS)
            out.writerow([page, path, "Messung" if run else "Aufwärmen", run, response.status,
                          len(body), "OK", f"{elapsed / 1e6:.6f}",
                          ("OK" if elapsed <= LIMIT_NS else "FEHLER") if run else "–"])
    if violations:
        raise SystemExit(f"NFR-01: {violations} responses above 2000 ms")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("publish", type=Path, help="Clean dotnet publish output directory")
    build = parser.parse_args().publish
    if not (build / "BudgetFlow.Web.dll").is_file() or any(
            item.is_symlink() or item.name == "App_Data" or ".db" in item.name.lower()
            for item in build.rglob("*")):
        parser.error("Use a fresh publish without application data or symlinks")
    with tempfile.TemporaryDirectory() as work:
        root = Path(work)
        shutil.copytree(build, root / "app")
        # Trust only the disposable loopback certificate for this test.
        (root / "cert.cnf").write_text(
            "[req]\nprompt=no\ndistinguished_name=dn\nx509_extensions=ext\n"
            "[dn]\nCN=localhost\n[ext]\nsubjectAltName=IP:127.0.0.1\n"
            "basicConstraints=critical,CA:FALSE\nsubjectKeyIdentifier=hash\n")
        subprocess.run(["openssl", "req", "-x509", "-newkey", "rsa:2048", "-nodes", "-days", "1",
                        "-config", "cert.cnf", "-keyout", "key.pem", "-out", "cert.pem"],
                       cwd=root, check=True, stderr=subprocess.DEVNULL)
        context = ssl.create_default_context(cafile=str(root / "cert.pem"))
        with serve(root):
            pass  # The app applies all migrations before listening.
        seed(root / "app" / "budgetflow.db")
        with serve(root) as port:
            measure(port, context)


if __name__ == "__main__":
    main()
