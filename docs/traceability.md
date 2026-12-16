# Traceability-Matrix – BudgetFlow

Der Abgabekandidat `v1.0-rc3` umfasst die lokale Basis und die [Erweiterungen EV-01 bis EV-11 mit Abnahmeszenarien](current/requirements.md). Abschnitte 1 bis 5 ordnen die bisherigen Nachweise ihren Entwicklungsständen zu. Abschnitt 6 nennt die in RC1 ergänzten und in RC2 erneut geprüften Fälle. Abschnitt 7 ordnet die Messungen und Gegenproben für RC2 ein. Abschnitt 8 behandelt die Regression in RC3.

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

Die [Abnahme der Basis](testing/acceptance-tests.md) dokumentiert 65 manuell und zwei mit Integrationstests geprüfte Kriterien. Die [Qualitätstests](testing/quality-tests.md) halten die damaligen Prüfbedingungen für NFR-01 bis NFR-08 fest. CON-01 bis CON-15 sind in den [Randbedingungen](requirements/constraints.md) beschrieben. Die Zuordnung der Meilensteine zu CON-14 steht im [Freigabeplan](planning/release-plan.md).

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

Die Ergebnisse für V5 bis V8 beruhen auf den damaligen lokalen Läufen. Das Archiv enthält die Berichte zu den versionsgebundenen Browserprüfungen. Die Skripte für V5, V6 und V8 gehörten zur damaligen Entwicklungsumgebung. [Evolutionsbericht und Prüfbedingungen](evolution/beta-2026-12-15.md)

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

Der [Produktionsnachweis](evolution/production-v9.md) ordnet CI und manuelle Prüfungen dem bereitgestellten Commit `bba0227` zu. Die spätere Dokumentations- und Hilfefassung `50e9ed6` bildet die Grundlage für den [Abgabekandidaten](planning/release-plan.md).

## 5. Externe Nachweise

| Beobachtung | Zuordnung | Prüfgrenze |
|---|---|---|
| [Budget und Saldo](testing/feedback-aenderungen.md) | EV-04, REQ-08, BudgetPlanningWarningTests | Historische Beobachtung und späterer automatisierter Test. Eine erneute externe Abnahme ist nicht belegt. |
| [Eingabe und Sparplanung](testing/praxistest.md) | EV-01 bis EV-07, MoneyInputTests, BetaAdjustmentTests | Die Zielabdeckung ist begrenzt. Ein tatsächlicher Überschuss bleibt sichtbar. |
| [Befragung Q04 bis Q12](testing/beta-befragung.md) | Bedienung, Übersichtlichkeit, wahrgenommene Geschwindigkeit | Sieben Einsendungen mit unterschiedlichen Testumfängen. Keine Messung der Laufzeit oder Zuordnung zu einem einzelnen Commit. |
| [Währungswahl Q14](planning/backlog.md) | CON-08, Erweiterungsvorschlag | Die geltende Währung bleibt EUR. |

## 6. Prüffälle seit v1.0-rc1

Die Tabelle nennt die erwarteten Ergebnisse und die zugehörigen Tests. Das Prüfprotokoll dokumentiert die tatsächlich ausgeführten Läufe.

| Bezug | Sollverhalten und Prüfebene | Test |
|---|---|---|
| EV-04 · REQ-08/14 | Die fünf Fälle mit vorbereiteten Statuswerten bzw. Fachobjekten zählen als Unit-Tests. Die Integrationsprüfung verwendet in SQLite gespeicherte Budgets und Buchungen. | [Warnungen und Summen](../tests/BudgetFlow.UnitTests/BudgetPlanningWarningTests.cs) · [Budgetservice](../tests/BudgetFlow.IntegrationTests/BudgetServiceTests.cs) |
| EV-05 · NFR-06 | Im Beispiel aus EV-05 sind für das zweite Ziel 999,99 von 1.000 EUR angespart. Trotz des Überschusses beim ersten Ziel zeigen das zweite Ziel und der Gesamtplan jeweils 99,9 % Deckung. | [Berechnung](../tests/BudgetFlow.UnitTests/SavingsCalculatorTests.cs) · [Sparplanung](../tests/BudgetFlow.IntegrationTests/SavingsGoalServiceTests.cs) · [Browser](../tests/browser/savings_reports.py) |
| EV-06 | Auch nach einer fehlerhaften Eingabe wie `123,456` im Simulationsfeld lassen sich Sparziele bearbeiten und löschen. Das Formular übermittelt die Simulation per POST. | [Simulation im Browser](../tests/browser/savings_reports.py) |
| REQ-03/04/09 | Beim Bearbeiten stehen nur Kategorien desselben Typs zur Wahl. Eine Buchung wird auch ohne JavaScript erst nach Bestätigung per POST gelöscht. Die Suche übermittelt den Suchbegriff im POST-Inhalt. Kombinierte Filter überstehen Speichern, Neuladen und Sprachwechsel in der Liste. | [Transaktionen im Browser](../tests/browser/transactions.py) |
| REQ-06 · BR-07 | In beiden Grenzmonaten berücksichtigen Übersicht und Auswertungen die Einnahme von 1,23 EUR am Monatsende. Die Testdaten sind der 31.01.0001 und der 31.12.9999. | [Datumsgrenzen](../tests/BudgetFlow.IntegrationTests/DashboardServiceTests.cs) |
| REQ-10/13 | Bei fehlenden Buchungen zeigt das Diagramm eine Lücke, die Jahrestabelle kennzeichnet den fehlenden Wert. Ausgleichende Buchungen ergeben in beiden Darstellungen einen Saldo von 0 EUR. | [Berichtsdaten](../tests/BudgetFlow.IntegrationTests/ReportAnalyticsTests.cs) · [Darstellung](../tests/browser/savings_reports.py) |
| EV-07 · NFR-02 | Monatsbeginn, Enddatum und Datenpunkte folgen in arabischer Darstellung derselben Zeitrichtung. | [Saldoverlauf im Browser](../tests/browser/dashboard.py) |
| EV-08 | Der Export enthält die Finanzdaten des angeforderten Kontos. Nach einem Fehler beim Entfernen der Dateien bleibt die Bereinigung wiederholbar. Daten aktiver Konten sind geschützt. | [Export und Kontolöschung](../tests/BudgetFlow.IntegrationTests/AccountDataTests.cs) · [Zwei Konten im Browser](../tests/browser/account.py) |

## 7. Zusätzliche Nachweise für v1.0-rc2

| Bezug | Prüfung | Ergebnis und Grenze |
|---|---|---|
| NFR-01 | [Messskript](../tests/performance/nfr01.py) mit 1.000 Buchungen und vier Ansichten | [40 vollständige Antworten](testing/nachweise/Performance_RC2.tsv) innerhalb von 2.000 ms. Einzelzugriff auf dem lokalen Rechner. |
| NFR-07 · UC-01 bis UC-09 | [Je ein Ablauf pro Use Case](../tests/browser/compatibility.py) in Chrome, Playwright Firefox und Playwright WebKit | [27 automatisierte Abläufe](testing/nachweise/Browser_RC2.tsv). Die manuelle Prüfung mit den drei installierten Browsern bleibt offen. |
| EV-10 · REQ-15 | Im Versuch die Karte nach Buchungsdatum sortieren | Der Integrationstest erkennt die falsche Reihenfolge. [Gegenproben](testing/gegenproben.md) |
| EV-04 · BR-06 | Im Versuch nur das höchste Kategorienlimit berücksichtigen | Der Unit-Test erkennt die fehlende Warnung. [Gegenproben](testing/gegenproben.md) |

Die [Entscheidungen des Entwicklers](eigenleistung.md) beschreiben die fachlichen Vorgaben. Die [Laufdokumentation](testing/rc2.md) weist die später mit Codex ausgeführten Prüfungen gesondert aus.

## 8. Prüfung für v1.0-rc3

| Bezug | Umsetzung | Prüfung |
|---|---|---|
| REQ-08 · BR-05/06 · NFR-06 | [BudgetStatusDto](../src/BudgetFlow.Application/Models.cs) hält Auslastung, Warnstufe und Balkenwert auseinander. [MoneyDisplay](../src/BudgetFlow.Web/MoneyDisplay.cs) formatiert den Wert. | [Zwölf Unit-Fälle](../tests/BudgetFlow.UnitTests/BudgetUtilizationTests.cs) und [Grenzwerte in beiden Ansichten](../tests/browser/budget_boundary.py) |
| NFR-01 · NFR-07 | Vier Ansichten mit 1.000 Buchungen und die neun Kernabläufe | [Messungen, Browserstände und offene manuelle Prüfung](testing/rc3.md) |
| NFR-03 · EV-08 | Datenübernahme bei getrennten Datenbanken | [Lokale Probe für V9, RC3, Neustart und Wiederherstellung](../tests/browser/rehearse_upgrade.py) |
