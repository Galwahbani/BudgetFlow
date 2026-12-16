"""Check cent-level differences around a 1,000 EUR budget on both pages."""
from datetime import date

from playwright.sync_api import expect

from dashboard import published_browser, register, serve


def set_language(page, language):
    if page.locator("html").get_attribute("lang") != language:
        page.locator(".bf-language-trigger:visible").first.click()
        page.locator(f'button[name=culture][value="{language}"]:visible').first.click()
        expect(page.locator("html")).to_have_attribute("lang", language)


def check_budgets(page, language, number, width, remainder, status):
    shown = number.replace(".", ",") if language == "de-DE" else number
    label = shown + (" %" if language == "de-DE" else "%")
    word = {"de-DE": "Prozent", "en-GB": "Percent", "ar": "بالمئة"}[language]

    page.goto("/Budgets")
    expect(page.locator(".bf-premium-gauge-center strong")).to_have_text(label)
    expect(page.locator(".bf-premium-utilization")).to_have_text(label)
    bar = page.locator(".bf-premium-budget-track")
    expect(bar).to_have_attribute("aria-valuetext", f"{shown} {word}")
    expect(bar).to_have_attribute("aria-valuemax", "100")
    assert float(bar.get_attribute("aria-valuenow")) == width
    gauge = page.locator(".bf-premium-gauge-progress")
    assert float(gauge.evaluate("e => e.style.getPropertyValue('--bf-gauge-value')")) == width
    assert bar.locator(".bf-premium-budget-progress").evaluate("e => e.style.width") == f"{width}%"
    if language == "de-DE":
        expect(page.locator(".bf-premium-budget-state")).to_have_text([status, status])
        expect(page.locator(".bf-premium-budget-remaining strong")).to_contain_text(remainder)
        expect(page.locator(".bf-premium-category-remaining")).to_contain_text(remainder)
    assert page.evaluate("document.documentElement.scrollWidth <= innerWidth"), ("budgets", language)

    page.goto("/")
    expect(page.locator(".bf-evo-budget-percent")).to_have_text([label, label])
    widths = page.locator(".bf-evo-budget-progress").evaluate_all("bars => bars.map(b => b.style.width)")
    assert widths == [f"{width}%", f"{width}%"], widths
    if language == "de-DE":
        expect(page.locator(".bf-evo-budget-amount")).to_contain_text([remainder, remainder])
        caption = {"Limit fast erreicht": "Noch verfügbar",
                   "Limit erreicht": "Budget ausgeschöpft",
                   "Überschritten": "Budget überschritten"}[status]
        expect(page.locator(".bf-evo-budget-caption")).to_have_text([caption, caption])
    assert page.evaluate("document.documentElement.scrollWidth <= innerWidth"), ("dashboard", language)


def check(browser, build, online):
    with serve(build, online) as (url, invitation):
        context = browser.new_context(base_url=url, ignore_https_errors=True, locale="de-DE",
                                      reduced_motion="reduce", viewport={"width": 390, "height": 900})
        try:
            page = context.new_page()
            page.set_default_timeout(8000)
            if online:
                register(page, "TestBudget", invitation)
            page.goto("/Budgets")
            for category in ("", "5"):
                page.locator('[data-bs-target="#budgetForm"]').first.click()
                page.fill("#LimitText", "1000")
                page.select_option("#budgetForm #CategoryId", category)
                page.click("#budgetForm button[type=submit]")
            expect(page.locator(".bf-budget-item")).to_have_count(2)

            # The same expenses count towards both the overall and the category budget.
            for amount, number, width, remainder, status in [
                ("999,99", "99.999", 99.999, "0,01", "Limit fast erreicht"),
                ("0,01", "100.0", 100, "0,00", "Limit erreicht"),
                ("0,01", "100.001", 100, "0,01", "Überschritten"),
            ]:
                set_language(page, "de-DE")
                page.goto("/Transactions?mode=new")
                page.fill("#AmountText", amount)
                page.fill("#DateText", date.today().strftime("%d.%m.%Y"))
                page.select_option("#CategoryId", "5")
                page.click(".bf-transaction-form button[type=submit]")
                expect(page.locator(".bf-transaction-form")).to_have_count(0)
                for language in ("de-DE", "en-GB", "ar"):
                    set_language(page, language)
                    check_budgets(page, language, number, width, remainder, status)
        finally:
            context.close()
    print("Budget boundaries passed", "online" if online else "standalone", flush=True)


if __name__ == "__main__":
    with published_browser() as (browser, output):
        for online in (False, True):
            check(browser, output, online)
