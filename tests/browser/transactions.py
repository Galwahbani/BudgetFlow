"""Exercise the calendar and transaction forms on isolated local instances."""

from playwright.sync_api import expect

from dashboard import published_browser, register, serve


def check_months(page):
    for year, month in [(1, 1), (9999, 12)]:
        for path in [f"/?month={month}&year={year}",
                     f"/Categories?month={month}&year={year}",
                     f"/Budgets?selectedMonth={month}&selectedYear={year}",
                     f"/Reports?Month={month}&Year={year}"]:
            response = page.goto(path)
            assert response.ok, (path, response.status)
            expect(page.locator(".validation-summary-errors")).to_have_count(0)
            expect(page.locator('input[type="number"][max="9999"]').first).to_have_value(str(year))

    for year, month in [(0, 1), (10000, 12), (2026, 13)]:
        assert page.goto(f"/?month={month}&year={year}").ok
        expect(page.locator(".validation-summary-errors")).to_be_visible()


def check_transactions(page, online):
    term = "Test-Reise"
    for category, description in [("1", "Test-Gehalt"), ("5", term)]:
        page.goto("/Transactions?mode=new")
        page.fill("#AmountText", "12,50")
        page.select_option("#CategoryId", category)
        page.fill("#Description", description)
        page.click(".bf-transaction-form .btn-primary")
        expect(page.locator(".bf-transaction-form")).to_have_count(0)

    rows = page.locator(".bf-evo-tx-item")
    expect(rows).to_have_count(2)
    search = page.locator("#bf-tx-search")
    search.fill(term)
    page.click(".bf-evo-search-submit")
    expect(rows).to_have_count(1)
    expect(rows).to_contain_text(term)
    assert term not in page.url
    assert term not in page.locator("a, form, button").evaluate_all(
        "elements => elements.map(e => e.href || e.formAction || e.action).join(' ')")
    if online:
        # Combine the search with the type, period and category menus.
        for index, label in [(0, "Ausgaben"), (1, "Dieser Monat")]:
            page.locator(".bf-evo-filter-select").nth(index).click()
            page.locator(".bf-evo-filter-menu.show").get_by_text(label, exact=True).click()
            expect(search).to_have_value(term)
            expect(rows).to_have_count(1)
        page.click(".bf-evo-filter-button")
        page.select_option("#FilterCategoryId", "5")
        page.click("#transactionFilters .btn-primary")
        expect(page.locator(".bf-filter-chip")).to_have_count(4)
        for language in ("en-GB", "de-DE"):
            page.locator(".bf-language-trigger:visible").first.click()
            page.locator(f'button[name=culture][value="{language}"]:visible').first.click()
            expect(page.locator("html")).to_have_attribute("lang", language)
            expect(page.locator(".bf-filter-chip")).to_have_count(4)
            expect(search).to_have_value(term)
        assert term not in page.url

    rows.locator("summary").click()
    rows.locator(".btn-outline-primary").click()
    expect(page.locator('#CategoryId option[value="1"]')).to_have_count(0)
    expect(page.locator('#CategoryId option[value="5"]')).to_have_count(1)
    page.fill("#AmountText", "23,45")
    page.click(".bf-transaction-form .btn-primary")
    expect(search).to_have_value(term)
    expect(rows).to_have_count(1)
    expect(rows).to_contain_text("23,45")
    page.reload()
    expect(search).to_have_value(term)
    if online:
        expect(page.locator(".bf-filter-chip")).to_have_count(4)
        for remaining in (3, 2, 1):
            page.locator("button.bf-filter-chip").first.click()
            expect(page.locator(".bf-filter-chip")).to_have_count(remaining)
            expect(search).to_have_value(term)
    assert term not in page.url
    for confirm in [False, True]:
        rows.locator("summary").click()
        rows.locator(".btn-outline-danger").click()
        expect(page.locator("h1")).to_contain_text("Transaktion wirklich löschen?")
        expect(page.locator("section.card")).to_contain_text(term)
        page.click('button[name="confirmed"]' if confirm else 'button.btn-outline-secondary')
        expect(search).to_have_value(term)
        expect(rows).to_have_count(0 if confirm else 1)
        assert term not in page.url
    page.goto("/Transactions")
    expect(rows).to_have_count(1)
    expect(rows).to_contain_text("Test-Gehalt")


def check(browser, output, online):
    with serve(output, online) as (url, invitation):
        context = browser.new_context(base_url=url, ignore_https_errors=True,
                                      java_script_enabled=online, reduced_motion="reduce")
        page = context.new_page()
        page.set_default_timeout(6000)
        if online:
            register(page, "TestTransactions", invitation)
        check_months(page)
        check_transactions(page, online)
        context.close()
        print("Calendar and transactions passed", "online" if online else "standalone without JS")


if __name__ == "__main__":
    with published_browser() as (browser, output):
        for online in (False, True):
            check(browser, output, online)
