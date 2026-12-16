"""Check savings forms and rendered annual reports using isolated fictional data."""
import json

from playwright.sync_api import expect

from dashboard import published_browser, register, serve


def check_savings(page):
    page.goto("/Plan")
    create = page.locator("#newGoal form")
    create.locator("[name=name]").fill("Bahnreise")
    create.locator("[name=target]").fill("1000")
    create.locator("[name=initial]").fill("999,99")
    create.locator("[name=rate]").fill("2,345")
    create.locator("button").click()
    expect(page.locator(".alert-danger")).to_be_visible()
    expect(create.locator("[name=name]")).to_have_value("Bahnreise")
    expect(create.locator("[name=rate]")).to_have_value("2,345")
    create.locator("[name=rate]").fill("1")
    create.locator("button").click()

    goal = page.locator(".bf-plan-goal")
    expect(goal.locator(".bf-plan-progress-info")).to_contain_text("99,9 %")
    expect(goal.locator(".bf-plan-progress-info")).to_contain_text("0,01")
    for bar in [goal.get_by_role("progressbar"), page.locator(".bf-plan-hero .bf-plan-track")]:
        expect(bar).to_have_attribute("aria-valuenow", "99.9")
        expect(bar.locator("span")).to_have_attribute("style", "width:99.9%")

    simulation = page.locator(".bf-plan-capacity-form")
    capacity = simulation.locator("[name=Capacity]")
    capacity.fill("123,45")
    simulation.locator("button").click()
    expect(page.locator(".bf-plan-capacity-amount")).to_contain_text("123,45")
    assert "capacity" not in page.url.lower() and "123" not in page.url

    goal.locator(".bf-plan-details > summary").first.click()
    add = goal.locator('form[action*="handler=AddContribution"]')
    add.locator("[name=amount]").fill("0,001")
    add.locator("button").click()
    expect(add.locator("[name=amount]")).to_be_visible()
    expect(add.locator("[name=amount]")).to_have_value("0,001")
    add.locator("[name=amount]").fill("0,01")
    add.locator("button").click()
    expect(goal.get_by_role("progressbar")).to_have_attribute("aria-valuenow", "100")
    expect(capacity).to_have_value("123,45")
    assert "capacity" not in page.url.lower() and "123" not in page.url

    capacity.fill("123,456")
    simulation.locator("button").click()
    expect(page.locator(".alert-danger")).to_be_visible()
    expect(capacity).to_have_value("123,456")
    goal.locator(".bf-plan-details > summary").last.click()
    edit = goal.locator('form[action$="handler=Edit"]')
    edit.locator("[name=name]").fill("Sommerreise")
    edit.locator("[name=target]").fill("1150,123")
    edit.locator("button").click()
    expect(edit.locator("[name=target]")).to_be_visible()
    expect(edit.locator("[name=target]")).to_have_value("1150,123")
    expect(edit.locator("[name=name]")).to_have_value("Sommerreise")
    expect(create.locator("[name=name]")).to_have_value("")
    edit.locator("[name=target]").fill("1150")
    edit.locator("button").click()
    expect(goal.locator("h3")).to_have_text("Sommerreise")

    capacity.fill("invalid")
    simulation.locator("button").click()
    expect(page.locator(".alert-danger")).to_be_visible()
    goal.locator(".bf-plan-details > summary").last.click()
    page.once("dialog", lambda dialog: dialog.accept())
    goal.locator('form[action$="handler=Delete"] button').click()
    expect(goal).to_have_count(0)
    expect(page.locator(".bf-plan-hero .bf-plan-track")).to_have_attribute("aria-valuenow", "0")


def check_reports(page):
    for category in ("1", "5"):
        page.goto("/Transactions?mode=new")
        page.fill("#AmountText", "42,50")
        page.fill("#DateText", "10.01.2025")
        page.select_option("#CategoryId", category)
        page.click(".bf-transaction-form button[type=submit]")
        expect(page.locator(".bf-transaction-form")).to_have_count(0)

    page.goto("/Reports?Year=2025&Month=0")
    rows = page.locator(".bf-report-table-card table:has(tfoot) tbody tr")
    expect(rows).to_have_count(12)
    expect(rows.first.locator("td").last).to_contain_text("0,00")
    expect(rows.nth(1)).to_contain_text("Keine Buchungsdaten")
    assert "€" not in rows.nth(1).inner_text()
    page.goto("/Reports?Year=2025&Month=0&ViewMode=charts")
    months = json.loads(page.locator("#reportData").text_content())["months"]
    assert months[0]["income"] == months[0]["expenses"] == 42.50
    assert months[0]["balance"] == 0
    assert all(months[1][name] is None for name in ("income", "expenses", "balance"))


def check(browser, output, online):
    with serve(output, online) as (url, invitation):
        context = browser.new_context(base_url=url, ignore_https_errors=True)
        page = context.new_page()
        page.set_default_timeout(6000)
        if online:
            register(page, "TestSavings", invitation)
        check_savings(page)
        check_reports(page)
        context.close()
        print("Savings and reports passed", "online" if online else "standalone")


if __name__ == "__main__":
    with published_browser() as (browser, output):
        for online in (False, True):
            check(browser, output, online)
