"""Run representative UC-01..09 flows locally. These complement the manual NFR-07 check."""
import argparse
import csv
import sys
from datetime import date, timedelta
from pathlib import Path

from playwright.sync_api import expect, sync_playwright
from dashboard import serve


def check(page, passed):
    today = date.today()
    rows = page.locator(".bf-evo-tx-item")

    def book(label, amount, category, day=today):
        page.goto("/Transactions?mode=new")
        page.fill("#AmountText", amount)
        page.fill("#DateText", day.strftime("%d.%m.%Y"))
        page.select_option("#CategoryId", category)
        page.fill("#Description", label)
        page.click(".bf-transaction-form button[type=submit]")
        expect(page.locator(".bf-transaction-form")).to_have_count(0)
        expect(rows.filter(has_text=label)).to_have_count(1)

    book("Gutschrift", "250", "1")
    book("Bahnfahrt", "25", "5")
    expect(rows).to_have_count(2)
    passed("UC-01", "Einnahme und Ausgabe gespeichert")

    trip = rows.filter(has_text="Bahnfahrt")
    trip.locator("summary").click()
    trip.locator(".btn-outline-primary").click()
    page.fill("#AmountText", "30,50")
    page.click(".bf-transaction-form button[type=submit]")
    expect(trip).to_contain_text("30,50")
    passed("UC-02", "Ausgabe auf 30,50 EUR geändert")

    book("Storno", "5", "5")
    cancel = rows.filter(has_text="Storno")
    cancel.locator("summary").click()
    cancel.locator(".btn-outline-danger").click()
    expect(page.locator("section.card")).to_contain_text("Storno")
    page.click('button[name="confirmed"]')
    expect(rows).to_have_count(2)
    expect(cancel).to_have_count(0)
    passed("UC-03", "Löschung bestätigt, beide anderen Buchungen erhalten")

    page.fill("#bf-tx-search", "Bahnfahrt")
    page.click(".bf-evo-search-submit")
    expect(rows).to_have_count(1)
    expect(trip).to_be_visible()
    passed("UC-04", "Suche liefert nur die gesuchte Fahrt")

    page.goto("/Categories")
    page.click(".bf-category-add")
    page.fill("#Name", "RC Testfahrten")
    page.select_option("#CategoryType", "1")
    page.click("#categoryForm button[type=submit]")
    expect(page.get_by_text("RC Testfahrten", exact=True).first).to_be_visible()
    page.goto("/Transactions?mode=new")
    expect(page.locator("#CategoryId")).to_contain_text("RC Testfahrten")
    passed("UC-05", "Neue Ausgabenkategorie bei der Erfassung auswählbar")

    page.goto(f"/Reports?Year={today.year}&Month={today.month}&ViewMode=table")
    expect(page.locator(".bf-report-table-card").first).to_contain_text("30,50")
    expect(page.locator("main")).to_contain_text("219,50")
    passed("UC-06", "Monatsausgaben 30,50 EUR, Saldo 219,50 EUR")

    page.goto("/Budgets")
    page.locator('[data-bs-target="#budgetForm"]').first.click()
    page.fill("#LimitText", "25")
    page.click("#budgetForm button[type=submit]")
    status = page.locator(".bf-premium-budget-remaining")
    expect(status).to_contain_text("25,00")
    page.reload()
    expect(status).to_contain_text("25,00")
    passed("UC-07", "Gesamtbudget 25 EUR nach erneutem Laden vorhanden")
    expect(status).to_contain_text("Budget überschritten")
    expect(status.locator("strong")).to_contain_text("5,50")
    passed("UC-08", "Überschreitung um 5,50 EUR sichtbar")

    page.goto("/Forecast")
    expect(page.locator(".bf-forecast-empty-description")).to_be_visible()
    month = today.replace(day=1)
    for i in range(3):
        month = (month - timedelta(days=1)).replace(day=1)
        book(f"Historie {i}", "100", "1", month)
    page.goto("/Forecast")
    page.locator(".bf-period", has_text="3 Monate").click()
    expect(page.locator(".bf-forecast-hero-amount")).to_contain_text("300,00")
    passed("UC-09", "Zunächst Datenlücke, dann Prognose für drei Monate 300 EUR")


def run():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("publish", type=Path, help="Clean dotnet publish output")
    parser.add_argument("browsers", nargs="+", choices=("chrome", "chromium", "firefox", "webkit"))
    args = parser.parse_args()
    if not __debug__ or not (args.publish / "BudgetFlow.Web.dll").is_file():
        parser.error("Use Python without -O and supply a clean publish directory")
    writer = csv.writer(sys.stdout, delimiter="\t", lineterminator="\n")
    writer.writerow(["Browser", "Version", "Anwendungsfall", "Ergebnis", "Prüfpunkt"])
    with sync_playwright() as pw:
        for name in args.browsers:
            with serve(args.publish, False) as (url, _):
                if name == "chrome":
                    browser = pw.chromium.launch(channel="chrome")
                else:
                    browser = getattr(pw, name).launch()
                try:
                    page = browser.new_page(base_url=url, ignore_https_errors=True,
                                            locale="de-DE", reduced_motion="reduce")
                    page.set_default_timeout(10000)
                    errors = []
                    page.on("pageerror", lambda error: errors.append(str(error)))

                    def passed(uc, result):
                        if errors:
                            raise RuntimeError(f"{name} {uc}: {errors!r}")
                        writer.writerow([name, browser.version, uc, "Bestanden", result])
                        sys.stdout.flush()

                    check(page, passed)
                finally:
                    browser.close()


if __name__ == "__main__":
    run()
