# Änderungsanalyse – Rückmeldungen der externen Beta

**Datum:** 15.12.2026. **Quelle:** externer Testbericht vom 14.12.2026; anschließende fachliche Bewertung und lokale Prüfung. Diese Analyse dokumentiert die tatsächliche Projektevolution, nicht einen behaupteten Änderungsauftrag des Dozenten.

## Ausgangslage und Entscheidung

Der Testbericht identifizierte Fehler und Verbesserungsvorschläge zu internationalisierten Beträgen, Kategorien, hohen Beträgen, Sparzielen, Budgets und Prognosen. Zunächst wurden die Punkte ohne Änderungen bewertet. Die Korrekturen sollen bestätigte Abweichungen und missverständliche Darstellung beheben, ohne bestehende Finanzdaten zu löschen oder den Projektumfang unnötig zu erweitern.

| Befund | Bewertung / Entscheidung | Betroffene Artefakte | Nachweis |
|---|---|---|---|
| Englischer Dezimalpunkt abgelehnt | Fehler; gemeinsamer Parser und Sprachformatierung | BR-01, MoneyInput, MoneyDisplay, PageModels, Ressourcen, JS | EV-01/07, Parser- und Browsertests |
| Übersetzte Kategorie doppelt anlegbar | Fehler; Aliasprüfung je Typ | REQ-05, BR-03, CategoryService, PredefinedCategoryAliases | EV-03, 18 parametrisierte Integrationstestfälle |
| Extrem große Einzelbeträge / Darstellung | Robustheitsrisiko; Grenze 1 Mio. EUR, Aggregatprüfungen | BR-01, Money, Anwendungsservices, Layouttests | EV-02, Grenzwert- und Layouttests |
| Sparziel übererfüllt | Tatsächliche Beiträge erhalten; Zielabdeckung und Überschuss trennen | Sparplanung, SavingsGoalService, Plan-View | EV-05, Beta-Integrationstest und Browser |
| Budget höher als Einnahmen | Keine Verletzung BR-05/06; beratender Hinweis | REQ-08, BudgetPlanningWarnings, Budget-/Dashboard-Views | EV-04, fünf Prüfungen in BudgetPlanningWarningTests inkl. Aggregat |
| Kategoriegrenzen höher als Gesamtbudget | Unabhängigkeit erhalten; Summe vergleichen und warnen | BR-06, BudgetPlanningWarnings | EV-04, Browser und Integration |
| Sparbeiträge und Prognose | Kein automatischer Abzug vom Transaktionssaldo; Erläuterung | BR-04/09, Plan-/Forecast-Views | EV-05/06, Browser |
| Registrierung/Anmeldung: ungenaue Meldungen und verlorene Eingaben | V8: feldbezogene Fehler, Livefeedback, Fokus und Erhalt nicht sensibler Eingaben; generische Anmeldefehler bleiben | EV-09, Razor-Views/PageModels, Ressourcen, CSS, JS | V8 Szenarien 17–20 (17 in drei Sprachen) |
| Komplexere Prognosen, Wiederholungen, weitere Komfortfunktionen | Zurückgestellt; kein Fehler des spezifizierten Algorithmus | REQ-12/16, Backlog | Keine Implementierung behauptet |

## Auswirkungen und Risiken

Die Schichtenarchitektur bleibt unverändert. Die Änderungen betreffen Validierung, Anwendungsservices, Darstellung, Ressourcen und Tests; keine neue Datenbankmigration. Bereits gespeicherte Daten bleiben erhalten. Eine strengere Bearbeitungsgrenze und bestehende übersetzte Namenskonflikte werden als Einschränkungen dokumentiert. Die Aliasliste erfordert Pflege bei Sprachänderungen. Die Warnungen verändern die Statusformel nicht. Die Prognose bleibt eine einfache Schätzung.

## Ergebnis und Freigabe

Lokale Release-Builds sowie 188 .NET-Tests, 140 Standalone-Browserprüfungen und 17 Online-Szenarien bestanden. Diese Korrekturen sind in `020cf00` eingecheckt, CI-geprüft und produktiv bereitgestellt. V8 wurde zusätzlich lokal geprüft: 188 .NET-Tests und 23 Online-Szenarien (211/211) bestanden. Keine neue Migration; CI und produktive Freigabe von V8 stehen aus. Siehe [Evolutionsbericht](evolution/beta-2026-12-15.md) und [Traceability](traceability.md).
