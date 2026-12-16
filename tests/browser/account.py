"""Verify account isolation, financial downloads and deletion on a fresh loopback server."""
import json

from playwright.sync_api import expect

from dashboard import published_browser, register, serve


def add_transaction(page, description):
    page.goto("/Transactions?mode=new")
    page.fill("#AmountText", "42,50")
    page.fill("#DateText", "10.11.2026")
    page.select_option("#CategoryId", "5")
    page.fill("#Description", description)
    page.click(".bf-transaction-form button[type=submit]")
    expect(page.locator(".bf-evo-tx-item")).to_have_count(1)


def exported_transactions(page):
    page.goto("/Account/Profile")
    with page.expect_download() as downloaded:
        page.click('form[action*="handler=Export"] button[type=submit]')
    file = downloaded.value
    assert file.suggested_filename.endswith(".json")
    export = json.loads(file.path().read_bytes())
    assert export["currency"] == "EUR" and export["moneyUnit"] == "cent"
    assert set(export["data"]) == {
        "Categories", "Transactions", "Budgets", "SavingsGoals", "SavingsContributions"
    }
    return [(row["Description"], row["AmountCents"]) for row in export["data"]["Transactions"]]


def check(browser, build):
    with serve(build, online=True) as (url, invitation):
        first = browser.new_page(base_url=url, ignore_https_errors=True)
        second = browser.new_page(base_url=url, ignore_https_errors=True)
        first.set_default_timeout(8000)
        second.set_default_timeout(8000)
        password = register(first, "TestAlpha", invitation)
        register(second, "TestBeta", invitation)
        add_transaction(first, "Alpha purchase")
        add_transaction(second, "Beta purchase")

        assert exported_transactions(first) == [("Alpha purchase", 4250)]
        assert exported_transactions(second) == [("Beta purchase", 4250)]

        # Use the fictional account's avatar initial as a synthetic PNG upload.
        avatar = first.locator(".bf-profile-avatar")
        image = avatar.screenshot(type="png")
        first.click(".bf-profile-photo-settings summary")
        first.set_input_files("#bf-profile-photo", {
            "name": "initial.png", "mimeType": "image/png", "buffer": image
        })
        first.click(".bf-photo-upload-form button[type=submit]")
        expect(avatar.locator("img")).to_be_visible()
        second.reload()
        expect(second.locator(".bf-profile-avatar img")).to_have_count(0)

        first.click(".bf-profile-danger-zone summary")
        first.fill("#deletePassword", password)
        first.fill("#deleteConfirmation", "NEIN")
        first.click(".bf-profile-danger-zone button[type=submit]")
        expect(first.locator(".bf-profile-validation")).to_contain_text(
            "Bitte bestätige die Kontolöschung vollständig.")
        assert exported_transactions(first) == [("Alpha purchase", 4250)]

        first.click(".bf-profile-danger-zone summary")
        first.fill("#deletePassword", password)
        first.fill("#deleteConfirmation", "LÖSCHEN")
        first.click(".bf-profile-danger-zone button[type=submit]")
        first.wait_for_url("**/Account/Login")
        expect(first.locator(".alert-info")).to_contain_text(
            "Dein Konto und die zugehörigen Daten wurden gelöscht.")
        first.goto("/Account/Profile")
        assert "/Account/Login" in first.url
        assert exported_transactions(second) == [("Beta purchase", 4250)]

        # A new identity with the same login name starts empty.
        register(first, "TestAlpha", invitation)
        assert exported_transactions(first) == []
        expect(first.locator(".bf-profile-avatar img")).to_have_count(0)
        first.close()
        second.close()
        print("Account isolation, export, photo and deletion checks passed (online)")


if __name__ == "__main__":
    with published_browser() as (browser, output):
        check(browser, output)
