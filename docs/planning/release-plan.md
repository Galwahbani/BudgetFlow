# Abgabe und Freigabe · Stand 16.12.2026

BudgetFlow lässt sich als ZIP-Datei mit Quellcode, Tests und Dokumentation weitergeben. Der lokale Start ist im [README](../../README.md) beschrieben. Die Unterlagen sind ohne Zugriff auf das private Repository lesbar. Für die erste Paketwiederherstellung werden das .NET-10-SDK und eine Paketquelle benötigt.

**Quellenlage.** Die Projektplanung nennt den 18.12.2026 um 23:59 Uhr MEZ als Termin. Das [Kursbuch](kursbezug.md) erklärt die Methoden. Die formalen Abgabebedingungen sind dort nicht festgelegt. Dateityp, Frist und Einreichungsweg bleiben mit der konkreten Aufgabenstellung abzugleichen.

**V9** ist die bereitgestellte Beta. Die Tags in [CON-14](../requirements/constraints.md) dienen der Zuordnung von Projektständen. Die Freigabe des nächsten Stands erfolgt getrennt von einer Bereitstellung auf dem Server.

## Meilensteine

| Tag | Remote-Prüfung am 16.12.2026 | Bezug |
|---|---|---|
| v0.1 | `c413a07` | Anforderungen |
| v0.2 | `a82c9c6` | Architektur und Entwurf |
| v0.3 | `b15c942` | Implementierung |
| v0.9 | `bba0227` | Auf GitHub verifiziert. Die spätere Dokumentationsüberarbeitung ist in diesem Tag noch nicht enthalten. |
| v1.0 | offen | Abschließend geprüfte Abgabe eindeutig kennzeichnen |

Die Commit-Angaben beziehen sich bei annotierten Tags auf das Ziel des Tags. Die tatsächliche Reihenfolge und der Zeitpunkt der Meilensteine müssen nachvollziehbar bleiben.

## Zuordnung der Abgabeunterlagen

Die folgende Orientierung beruht auf den im Projekt dokumentierten Lernzielen. Sie enthält keine Annahmen über die Gewichtung durch den Prüfer.

| Lernziel | Beleg am Beispiel der Transaktionsübersicht |
|---|---|
| LZ1 · Anforderungen | [REQ-15](../requirements/functional-requirements.md) für die Liste und [EV-10](../evolution/dashboard-v9.md) für die Karte unterscheiden. |
| LZ2 · Architektur | Anhand der [Projektabhängigkeiten](../current/architecture.md) den Weg einer Anfrage bis zum Repository verfolgen. |
| LZ3 · Detailentwurf | Das [Sequenzdiagramm](../current/diagrams/dashboard.svg) zeigt die getrennte Abfrage von Monatswerten und zuletzt erfassten Buchungen. |
| LZ4 · Implementierung | Die Sortierung und Begrenzung in [TransactionRepository](../../src/BudgetFlow.Infrastructure/TransactionRepository.cs) mit der [Anzeige](../../src/BudgetFlow.Web/Pages/Index.cshtml) vergleichen. |
| LZ5 · Qualitätssicherung | [Integrationstest](../../tests/BudgetFlow.IntegrationTests/TransactionServiceTests.cs) für die Reihenfolge und [Browserprüfung](../../tests/browser/dashboard.py) für die Bedienung vergleichen. |
| LZ6 · Evolution und Konfigurationsmanagement | Von der [Änderungsanalyse](../change-request.md) über die [Zuordnung der Tests](../traceability.md) zum [ausgelieferten Commit](../evolution/production-v9.md) gehen. |

## Externe Prüfung und Rückmeldung

Die [Beta-Befragung](../testing/beta-befragung.md) enthält sieben Rückmeldungen. Der [technische Einzelbericht](../testing/praxistest.md) beschreibt einen gesonderten Durchlauf. Die [Auswertung der Vorschläge](../testing/feedback-aenderungen.md) verknüpft den Befund zur Budgetplanung mit der Umsetzung und den Tests.

## Freigabe und Einreichung

- [ ] Die [Reflexion](../reflexion.md) auf persönliche Erfahrungen prüfen und den [Einsatz von Hilfsmitteln](../ki-nutzung.md) mit den geltenden Vorgaben abgleichen.
- [ ] Gewünschte Abgabeform und Termin der tatsächlichen Aufgabenstellung entnehmen. Nur die geforderten Unterlagen weitergeben.
- [ ] Nach fachlicher Freigabe den geprüften Stand zusammenführen. Zielcommit und CI des gewünschten Release-Stands kontrollieren. Die Kennzeichnung als `v1.0` bedarf einer gesonderten Freigabe.
- [ ] Bei einer ZIP-Abgabe die Dateien des ausgewählten Commits und die mitgelieferten Nachweise nach dem Entpacken prüfen. Den Einreichungsbeleg aufbewahren.

Die [Roadmap](roadmap.md) trennt spätere Produktentscheidungen vom vorliegenden Umfang.
