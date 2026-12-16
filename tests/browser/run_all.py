"""Run all browser scenarios against freshly published, isolated instances."""
import argparse

import account
import budget_boundary
import dashboard
import savings_reports
import transactions


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--browser", choices=("chromium", "chrome", "firefox", "webkit"),
                        default="chromium")
    args = parser.parse_args()
    if not __debug__:
        parser.error("Tests require Python without -O")
    with dashboard.published_browser(args.browser) as (browser, output):
        print(f"{args.browser} {browser.version}", flush=True)
        for online in (False, True):
            transactions.check(browser, output, online)
            savings_reports.check(browser, output, online)
            dashboard.check(browser, output, online)
            budget_boundary.check(browser, output, online)
        account.check(browser, output)
