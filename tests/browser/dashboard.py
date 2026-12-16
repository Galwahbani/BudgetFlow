"""Run dashboard checks against fresh loopback instances of a local Release publish."""
import os
from collections import deque
from threading import Thread
import secrets
import shutil
import subprocess
import tempfile
from contextlib import contextmanager
from datetime import date, timedelta
from pathlib import Path

from playwright.sync_api import expect, sync_playwright


@contextmanager
def serve(build, online):
    with tempfile.TemporaryDirectory() as work:
        root = Path(work)
        publish = root / "app"
        shutil.copytree(build, publish)
        assert not (publish / "App_Data").exists()
        assert not (publish / "budgetflow.db").exists()
        subprocess.run(["openssl", "req", "-x509", "-newkey", "rsa:2048", "-nodes",
                        "-days", "1", "-subj", "/CN=localhost", "-keyout", "key.pem",
                        "-out", "cert.pem"], cwd=root, check=True, stderr=subprocess.DEVNULL)
        invitation = secrets.token_hex(12)
        env = dict(PATH=os.environ["PATH"], DOTNET_ROOT=os.environ.get("DOTNET_ROOT", ""),
                   BudgetFlow__OnlineMode=str(online),
                   BudgetFlow__BehindLocalProxy="false", BudgetFlow__InvitationCode=invitation,
                   ASPNETCORE_URLS="https://127.0.0.1:0",
                   Kestrel__Certificates__Default__Path=str(root / "cert.pem"),
                   Kestrel__Certificates__Default__KeyPath=str(root / "key.pem"),
                   **{"Logging__LogLevel__Microsoft.Hosting.Lifetime": "Information"},
                   Logging__LogLevel__Default="Information",
                   HOME=work)
        with subprocess.Popen(["dotnet", "BudgetFlow.Web.dll"], cwd=publish,
                              env=env, stdout=subprocess.PIPE, text=True) as server:
            try:
                for line in server.stdout:
                    if "Now listening on: https://127.0.0.1:" in line:
                        url = line.split()[-1]
                        break
                else:
                    raise RuntimeError("No loopback listener")
                # Drain the log without keeping form or account information.
                Thread(target=deque, args=(server.stdout, 0), daemon=True).start()
                yield url, invitation
            finally:
                server.terminate()
                server.wait(timeout=10)


def register(page, username, invitation):
    password = secrets.token_hex(12) + "0Aa!"
    page.goto("/Account/Register")
    for field, value in [("username", username), ("password", password),
                         ("confirmation", password), ("invitation", invitation)]:
        page.fill("#" + field, value)
    page.click(".bf-auth-form button[type=submit]")
    page.wait_for_url("**/Account/Login")
    page.fill("#username", username)
    page.fill("#password", password)
    page.click(".bf-auth-form button[type=submit]")
    page.wait_for_url("**/")
    return password


def check(browser, build, online):
    with serve(build, online) as (url, invitation):
        errors = []

        def new_page():
            context = browser.new_context(base_url=url, ignore_https_errors=True,
                                          reduced_motion="reduce",
                                          viewport={"width": 1440, "height": 1050})
            page = context.new_page()
            page.on("pageerror", lambda error: errors.append(str(error)))
            page.set_default_timeout(6000)
            page.goto("/")
            return page

        page = new_page()
        if online:
            assert "/Account/Login" in page.url
            register(page, "TestAlpha", invitation)
        recent = page.locator(".bf-recent")
        rows = recent.locator("li")
        eye = page.locator(".bf-privacy-toggle")
        expect(recent.locator("p:visible")).to_have_count(1)
        expect(rows).to_have_count(0)
        expect(page.locator(".bf-flow-empty")).to_be_visible()
        today = date.today()
        last_month = today.replace(day=1) - timedelta(days=1)
        for name, category, amount, day in [
            ("Oldest", "5", "12", today), ("Salary", "1", "2000", today),
            ("Groceries", "5", "39.25", today), ("Backdated", "8", "17,30", last_month)
        ]:
            recent.locator(".bf-recent-add").click()
            assert "mode=new" in page.url
            page.fill("#AmountText", amount)
            page.fill("#DateText", day.strftime("%d.%m.%Y"))
            page.select_option("#CategoryId", category)
            page.fill("#Description", name)
            page.click(".bf-transaction-form button[type=submit]")
            expect(page.locator(".bf-transaction-form")).to_have_count(0)
            page.goto("/")
            expect(rows.first).to_contain_text(name)
        labels = rows.locator(".bf-evo-tx-information strong")
        expect(labels).to_have_text(["Backdated", "Groceries", "Salary"])
        expect(rows.first.locator("time")).to_have_attribute("datetime", str(last_month))
        expect(rows.first).to_contain_text("17,30")
        expect(rows.last).to_contain_text("+")
        page.goto("/?month=1&year=2000")
        expect(labels).to_have_text(["Backdated", "Groceries", "Salary"])
        expect(page.locator(".bf-flow-empty")).to_be_visible()
        box = rows.first.bounding_box()
        # Click through the stretched card link, away from the separate add action.
        page.mouse.click(box["x"] + 30, box["y"] + 25)
        page.wait_for_url("**/Transactions")
        assert "/Transactions" in page.url and "mode=" not in page.url
        page.goto("/Budgets")
        page.locator('[data-bs-target="#budgetForm"]').first.click()
        page.fill("#LimitText", "2500")
        page.click("#budgetForm button[type=submit]")
        page.goto("/")
        warning = page.locator('[data-testid="budget-planning-warnings"]')
        expect(warning).to_be_visible()
        expect(page.locator(".bf-recent + .bf-flow-panel")).to_be_visible()
        flow = page.locator("#bf-flow-interactive")
        canvas = page.locator("#bf-dashboard-chart")
        expect(canvas).to_be_visible()
        eye.press("Space")
        expect(eye).to_have_attribute("aria-pressed", "true")
        expect(page.locator(".bf-sensitive:visible")).to_have_count(0)
        assert "€" not in page.locator(".bf-dashboard").inner_text()
        snapshot = page.locator(".bf-dashboard").aria_snapshot()
        assert "Backdated" not in snapshot and "€" not in snapshot
        assert "budgetflow-dashboard-private" not in page.evaluate("Object.keys(localStorage)")
        assert page.evaluate("Object.entries(sessionStorage)") == [["budgetflow-dashboard-private", "1"]]
        expect(warning).to_be_hidden()
        expect(flow).to_be_hidden()
        expect(canvas).to_be_hidden()
        expect(recent.locator(".bf-recent-add")).to_be_visible()
        expect(recent.locator(".stretched-link")).to_be_visible()
        page.reload()
        expect(rows.first).to_be_hidden()
        page.locator(".bf-dashboard-prev").click()
        expect(rows.first).to_be_hidden()
        page.goto("/")
        tab = page.context.new_page()
        tab.goto("/")
        expect(tab.locator(".bf-recent-row").first).to_be_visible()
        tab.close()
        eye.press("Enter")
        expect(warning).to_be_visible()
        expect(rows.first).to_be_visible()
        expect(canvas).to_be_visible()
        page.wait_for_function("Chart.getChart('bf-dashboard-chart').width > 0")
        flow.press("Home")
        expect(page.locator("#bf-flow-announcement")).to_contain_text("€")
        flow.press("ArrowRight")
        expect(page.locator("#bf-flow-selection")).to_have_attribute("visibility", "visible")
        flow.press("Escape")
        expect(page.locator("#bf-flow-selection")).to_have_attribute("visibility", "hidden")
        flow.locator("svg").hover()
        expect(page.locator("#bf-flow-tooltip")).to_be_visible()
        if online:
            other = new_page()
            register(other, "TestBeta", invitation)
            expect(other.locator(".bf-recent-row")).to_have_count(0)
            assert "Backdated" not in other.content()
            other.context.close()
        # Storage can be blocked by browser policy.
        blocked = page.context.new_page()
        blocked.add_init_script("""Object.defineProperty(window, 'sessionStorage', {
            get() { throw new DOMException('Unavailable', 'SecurityError'); }
        })""")
        blocked.goto("/")
        blocked.locator(".bf-privacy-toggle").click()
        expect(blocked.locator(".bf-recent-row").first).to_be_hidden()
        blocked.locator(".bf-privacy-toggle").click()
        expect(blocked.locator(".bf-recent-row").first).to_be_visible()
        blocked.close()
        mode = "online" if online else "standalone"
        print(f"Dashboard checks passed ({mode})", flush=True)
        for lang in ["de-DE", "en-GB", "ar"]:
            page.locator(".bf-language-trigger:visible").first.click()
            page.locator(f'button[name=culture][value="{lang}"]:visible').first.click()
            expect(page.locator("html")).to_have_attribute("lang", lang)
            expect(page.locator("html")).to_have_attribute("dir", "rtl" if lang == "ar" else "ltr")
            # The SVG advances to the right in every locale. Match both axis endpoints.
            axis = page.locator(".bf-flow-axis span")
            expect(axis.last).to_have_text(today.strftime("%d.%m.%Y"))
            assert axis.first.bounding_box()["x"] < axis.last.bounding_box()["x"], lang
            points = flow.locator(".bf-flow-point")
            expect(points.last).to_have_attribute("data-date", axis.last.inner_text())
            assert float(points.last.get_attribute("cx")) == 320, lang
            assert "Dashboard." not in recent.inner_text()
            assert "Dashboard." not in eye.get_attribute("aria-label")
            for theme in ["light", "dark"]:
                if page.locator("html").get_attribute("data-bs-theme") != theme:
                    page.locator("#bf-theme-toggle").click()
                for width in [1440, 390, 320]:
                    page.set_viewport_size({"width":width,"height":1080})
                    page.evaluate("scrollTo(0,0)")
                    expect(rows.first).to_be_visible()
                    assert page.evaluate("document.documentElement.scrollWidth <= innerWidth"), (lang, width)
                    assert recent.evaluate("e => e.scrollWidth <= e.clientWidth"), (lang, width)
                    eye.click()
                    expect(page.locator(".bf-sensitive:visible")).to_have_count(0)
                    eye.click()
                    expect(flow).to_be_visible()
        assert not errors, errors
        print(f"18 layout checks passed ({mode})", flush=True)
        page.context.close()


@contextmanager
def published_browser(name="chromium"):
    """Publish once and start a browser for isolated test instances."""
    with tempfile.TemporaryDirectory() as output, sync_playwright() as playwright:
        project = Path(__file__).resolve().parents[2] / "src" / "BudgetFlow.Web"
        subprocess.run(["dotnet", "publish", str(project), "-c", "Release", "-m:1",
                        "--no-build", "--self-contained", "false", "-o", output],
                       check=True)
        if name == "chromium":
            browser = playwright.chromium.launch(executable_path=shutil.which("chromium"))
        elif name == "chrome":
            browser = playwright.chromium.launch(channel="chrome")
        else:
            browser = getattr(playwright, name).launch()
        try:
            yield browser, output
        finally:
            browser.close()


if __name__ == "__main__":
    with published_browser() as (browser, output):
        for online in (False, True):
            check(browser, output, online)
