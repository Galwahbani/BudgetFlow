# Traceability-Matrix – BudgetFlow

Stand 16.12.2026. Die ursprünglichen IDs und Testnachweise bleiben erhalten. Die Matrix verknüpft die akademische Basis mit den nachträglichen EV-Erweiterungen; historische Prüfungen sind nicht als neu ausgeführte Einzeltests zu verstehen.

## 1. Akademische Basis

| Anforderung | Use Case / User Story | Umsetzung | Historischer Testnachweis |
|---|---|---|---|
| REQ-01/02 | UC-01 / US-01/02 | TransactionService, Transaction, Money | AC-01/02, TransactionServiceTests, TransactionTests, MoneyTests |
| REQ-03 | UC-02 / US-03 | TransactionService.UpdateAsync | AC-03, TransactionServiceTests |
| REQ-04 | UC-03 / US-04 | TransactionService | AC-04, TransactionServiceTests |
| REQ-05 | UC-05 / US-05 | Category, CategoryService, CategoryRepository | AC-05, CategoryTests, CategoryServiceTests, DatabaseTests |
| REQ-06 | UC-06 / US-06 | OverviewService, FinancialCalculator | AC-06, FinancialCalculatorTests, ReportingServiceTests |
| REQ-07 | UC-07 / US-07 | Budget, BudgetService | AC-07, BudgetTests, BudgetServiceTests |
| REQ-08 | UC-08 / US-08 | BudgetService, FinancialCalculator | AC-08, FinancialCalculatorTests, BudgetServiceTests |
| REQ-09 | UC-04 / US-09 | TransactionService, TransactionRepository | AC-09, TransactionServiceTests |
| REQ-10 | UC-06 / US-10 | OverviewService, Reports, Chart.js | AC-10, ReportingServiceTests |
| REQ-11/12 | Zurückgestellt | CSV-Export / automatische wiederkehrende Transaktionen nicht vorgesehen | Nicht anwendbar im ursprünglichen v1.0-Umfang |
| REQ-13 | UC-06 / US-11 | OverviewService, FinancialCalculator | AC-11, ReportingServiceTests |
| REQ-14 | UC-07 / US-12 | BudgetService, Budget | AC-12, BudgetServiceTests, DatabaseTests |
| REQ-15 | UC-04 / US-13 | Transactions, TransactionRepository | AC-13, TransactionServiceTests, DatabaseTests |
| REQ-16 | UC-09 / US-14 | ForecastService, ForecastCalculator | AC-14, ForecastCalculatorTests, ReportingServiceTests |

Die vollständigen 67 ursprünglichen Kriterien mit Ist-Ergebnissen stehen in [acceptance-tests.md](testing/acceptance-tests.md). NFR-01 bis NFR-08 sind in [quality-tests.md](testing/quality-tests.md) mit den damaligen Prüfbedingungen nachverfolgbar. CON-01 bis CON-15 sind in [constraints.md](requirements/constraints.md) beschrieben; insbesondere die lokalen Betriebsbedingungen und der noch offene Tag `v1.0` sind nicht durch Online-Tests bzw. Testquoten ersetzt.

## 2. Ergänzungen und Regression bis V8

| ID | Implementierung | Historischer Nachweis (15.12.2026) |
|---|---|---|
| EV-01 | MoneyInput; Transaction-/Budget-/Plan-PageModels | MoneyInputTests (32), V5 Dezimal-/Ablehnungs-/Summenprüfungen |
| EV-02 | Money.ValidateEntryAmount; TransactionService, BudgetService, SavingsGoalService | BetaAdjustmentTests: EntryLimitAppliesToTransactionsAndBudgetsOnCreateAndUpdate, SavingsLimitAndOverfundingPreserveActualAmounts; V5 Grenzwerte; V6 Szenario 16 |
| EV-03 | PredefinedCategoryAliases, CategoryService | BetaAdjustmentTests.LocalizedPredefinedNameCannotBeCreatedOrRenamed (18); V5 EN/AR-Konflikte |
| EV-04 | BudgetPlanningWarnings; _BudgetPlanningWarnings; Budget-/Dashboard-Views | BudgetPlanningWarningTests (5 inkl. Aggregat); V5 exakte Hinweise und Rücknahme; V6 Szenario 16 |
| EV-05 | SavingsGoalService, Plan-View | SavingsLimitAndOverfundingPreserveActualAmounts; V5 130 EUR bei Ziel 100 EUR; V6 Szenarien 09/16 |
| EV-06 | Forecast-/Plan-Views, unveränderte Prognoselogik | V5 12-Monats-Prognose, unklarer Termin und Null-Simulation; V6 Szenario 08 |
| EV-07 | MoneyDisplay, Ressourcen, dashboard.js/reports.js/forecast.js | V5 84 Layoutprüfungen und Währungs-/Eingabeprüfungen; V6 Szenario 12 |
| EV-08 | Online-Registrierung/Anmeldung, getrennte Kontodaten und Export/Löschung | V6 und V8 Szenarien 00, 01, 10–16 einschließlich Zwei-Konten-Isolation und Löschung |
| EV-09 | Login-/Register-PageModels und Views, ASP.NET Core Identity, auth-validation.js, account.css, DE/EN/AR-Ressourcen; bestehende Online-Architektur (EV-08) | V8 Szenario 17 DE/EN/AR, 18 Livefeedback, 19 fehlende Anmeldedaten, 20 Registrierung/Namenskonflikt/Anmeldung/Löschung |

Alle genannten aktuellen Prüfungen bestanden im jeweiligen lokalen Lauf. Details, Grenzen und Reproduzierbarkeit: [Evolutionsbericht](evolution/beta-2026-12-15.md). Diese Zuordnung ist keine vollständige Quellcodeabdeckung. Die endgültige Abgabeversion muss über ihren Commit/Tag identifizierbar sein; diese Zuordnung ist nach Auswahl des v1.0-Stands zu bestätigen.

## 3. Übersicht V9

| Ergänzung | Bezug und Umsetzung | Nachweis |
|---|---|---|
| EV-10 – Zuletzt erfasste Transaktionen und Direkteinstieg | REQ-01/02/06/15, TransactionRepository, TransactionService, IndexModel, Razor-Übersicht | TransactionServiceTests: beide Fälle mit Präfix `RecentForDashboard_`, Browserprüfung der Karte und Navigation |
| EV-11 – Sichtschutz | NFR-02/04, Übersicht, dashboard-privacy.js, site.css, drei Sprachressourcen | Browserprüfung von Maskierung, Tabwechsel, Neuladen und Diagrammbedienung |

[Anforderungen, Entwurf und Testbedingungen](evolution/dashboard-v9.md)

## 4. Abgleich V9 und Übergabe

| Fall | Umsetzung | Nachweis |
|---|---|---|
| EV-10 · Nachtrag für einen Vormonat | `ListRecentlyAddedAsync` sortiert nach ID. Die reguläre Liste behält die Sortierung nach Buchungsdatum gemäß REQ-15. | [TransactionServiceTests](../tests/BudgetFlow.IntegrationTests/TransactionServiceTests.cs) · `RecentForDashboard_ReturnsLastThreeInsertionsAcrossMonths` und `RecentForDashboard_HandlesEmptyAndPartialListsAfterDeletion` |
| EV-10 · Karte, Plus und direkt folgender Saldoverlauf | [Übersicht](../src/BudgetFlow.Web/Pages/Index.cshtml) und [Seitenmodell](../src/BudgetFlow.Web/Pages/Index.cshtml.cs) | [Dashboard-Prüfung](../tests/browser/dashboard.py) in beiden Betriebsarten |
| EV-11 · Darstellung und Tab-Speicher | [Sichtschutz](../src/BudgetFlow.Web/wwwroot/js/dashboard-privacy.js) | [Browserbefund](evolution/dashboard-v9.md) und [offene Datenschutzprüfung](datenschutz-interessenabwaegung.md) |
| Hilfetexte zu EV-08/10/11 | [FAQ](../src/BudgetFlow.Web/Pages/Help.cshtml) und Sprachressourcen | [Lokale Prüfung nach V9](testing/documentation-v9.md) |

Der [Produktionsnachweis](evolution/production-v9.md) ordnet CI und manuelle Prüfungen dem bereitgestellten Commit zu. Der akademische Abgabeumfang bleibt im [Freigabeplan](planning/release-plan.md) offen.

## 5. Externe Nachweise

| Beobachtung | Zuordnung | Prüfgrenze |
|---|---|---|
| [Budget und Saldo](testing/feedback-aenderungen.md) | EV-04, REQ-08, BudgetPlanningWarningTests | Historische Beobachtung und späterer automatisierter Test. Eine erneute externe Abnahme ist nicht belegt. |
| [Eingabe und Sparplanung](testing/praxistest.md) | EV-01 bis EV-07, MoneyInputTests, BetaAdjustmentTests | Die Zielabdeckung ist begrenzt. Ein tatsächlicher Überschuss bleibt sichtbar. |
| [Befragung Q04 bis Q12](testing/beta-befragung.md) | Bedienung, Übersichtlichkeit, wahrgenommene Geschwindigkeit | Sieben Einsendungen mit unterschiedlichen Testumfängen. Keine Messung der Laufzeit oder Zuordnung zu einem einzelnen Commit. |
| [Währungswahl Q14](planning/backlog.md) | CON-08, Erweiterungsvorschlag | Die geltende Währung bleibt EUR. |
