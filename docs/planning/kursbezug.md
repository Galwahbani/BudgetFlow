# Vom Kursmaterial zum Projektnachweis

**Software Engineering · Hochschule Flensburg · Wintersemester 2026/27**

Die Zuordnung folgt den sechs Lernzielen im [Projektplan](../planning/release-plan.md). Die Kapitelnummern beziehen sich auf die vollständige Ausgabe von Kai Petersen vom 09.03.2026.

## LZ1 · Anforderungen

Kapitel 1 behandelt den Nutzen von Software. Kapitel 2 trennt Anforderungen, Qualitätsmerkmale und Randbedingungen (§ 2.2) und erläutert Kontext, Szenarien und Validierung (Abschnitte 2.4, 2.5.5 und 2.8).

Bei BudgetFlow führt der Wunsch nach einer schnellen Monatsübersicht zu zwei Fragen. Welche Buchungen gehören in den Monatswert? Welche Buchung wurde zuletzt angelegt? An einem nachgetragenen Kinobesuch lässt sich prüfen, ob diese beiden Begriffe sauber getrennt sind.

[Vision](../requirements/vision.md) · [Kontext](../requirements/system-context.md) · [Stakeholder](../requirements/stakeholder.md) · [Regeln und Funktionen](../requirements/functional-requirements.md) · [Qualität](../requirements/quality-requirements.md) · [Szenarien](../requirements/use-cases.md) · [Priorisierung](../requirements/prioritization.md)

## LZ2 · Architektur

Kapitel 3.1, 3.3.3 und 3.4 verbinden die statische Aufteilung mit Laufzeitverhalten und Entwurfsentscheidungen. Die vier Anwendungsprojekte trennen Fachregeln, Anwendungsfälle, Datenspeicherung und Oberfläche. Die Aufteilung lässt sich am Zugriff auf die zuletzt erfassten Buchungen prüfen. Die Darstellung braucht keine eigene SQL-Abfrage.

[Ursprüngliche Architektur](../architecture/architecture.md) · [Fünf Entscheidungen](../architecture/adr/README.md) · [Heutige Abhängigkeiten](../current/architecture.md) · [Bereitstellung](../current/diagrams/deployment.svg)

## LZ3 · Entwurf

Kapitel 4.1 und 4.2 behandeln Entwurfsprinzipien und ihre Darstellung. Das Klassenmodell erklärt den Aufbau der Fachobjekte. Das Sequenzdiagramm zeigt, wo im selben Seitenaufruf Monatswerte und letzte Eingaben getrennt abgefragt werden. Die Datenmodelle dokumentieren die ursprüngliche lokale Lösung und die zusätzlichen Daten der Beta.

[Klassen](../design/class-design.md) · [Datenmodell der Basis](../design/data-model.md) · [Aktuelles Datenmodell](../current/data-model.md) · [Sequenzdiagramm](../current/diagrams/dashboard.svg) · [Oberfläche](../current/ui-ux-design.md)

## LZ4 · Implementierung

Kapitel 5.1 bis 5.4 behandeln objektorientierte Umsetzung, Kommentare, Konventionen und Hinweise auf Entwurfsprobleme. Die Methode `ListRecentlyAddedAsync` macht die Sortierabsicht direkt im Namen sichtbar. Ihre Implementierung sortiert absteigend nach ID und begrenzt erst dann die Ergebnismenge. Die reguläre Liste nutzt das Buchungsdatum.

[Konventionen](../coding-standard.md) · [Schnittstelle](../../src/BudgetFlow.Application/ITransactionRepository.cs) · [Repository](../../src/BudgetFlow.Infrastructure/TransactionRepository.cs) · [Razor-Seite](../../src/BudgetFlow.Web/Pages/Index.cshtml) · [Installation](../../README.md)

## LZ5 · Qualitätssicherung

Kapitel 6.1 und 6.4 unterscheiden Verifikation und Validierung sowie statische und dynamische Verfahren. Kapitel 7 (ab S. 245) behandelt statische Prüfungen. Kapitel 8 (ab S. 278) erklärt dynamische Tests und Abschnitt 8.4 (S. 305) die Teststufen. Ein Vergleich der Anforderungs- und Testkennungen prüft die Unterlagen. Ein Integrationstest prüft die Reihenfolge mit SQLite. Erst die Bedienprobe zeigt, ob die zwei Zeitbezüge auf der Oberfläche verständlich sind. Ein grüner Testlauf allein beantwortet diese letzte Frage nicht.

[Akzeptanzkriterien](../requirements/user-stories.md) · [Abnahme](../testing/acceptance-tests.md) · [Qualitätstests](../testing/quality-tests.md) · [Integrationstest](../../tests/BudgetFlow.IntegrationTests/TransactionServiceTests.cs) · [Prüflauf V9](../testing/documentation-v9.md) · [Prüflauf RC2](../testing/rc2.md) · [Prüflauf RC3](../testing/rc3.md) · [Gegenproben](../testing/gegenproben.md) · [Externe Rückmeldungen](../testing/beta-befragung.md)

## LZ6 · Evolution und Konfigurationsmanagement

Die Abschnitte 2.9.1 (S. 77) und 2.9.2 (S. 80) beschreiben Nachverfolgbarkeit und Versionierung. *Processes* ordnet Entwicklungsschritte in den Lebenszyklus ein. Kapitel 9 über Scrum (S. 327) und Kapitel 10 über Extreme Programming (S. 346) bieten Vergleichspunkte für Backlog, kurze Rückmeldeschleifen, automatisierte Tests und kontinuierliche Integration. Die vorhandenen Belege dokumentieren ein Einzelprojekt. Aus einem Backlog allein lassen sich weder Scrum-Rollen noch Sprint-Ereignisse oder Paarprogrammierung ableiten.

[Änderungsanalyse](../change-request.md) · [Matrix](../traceability.md) · [Backlog](../planning/backlog.md) · [CI](../testing/continuous-integration.md) · [Versionen](../../CHANGELOG.md) · [Eigenleistung](../eigenleistung.md) · [Reflexion](../reflexion.md)

## Quelle und Abgrenzung

Petersen, Kai (2026). *Software Engineering: An Introduction to Key Activities, Processes, and Tools*. Fassung vom 9. März 2026, 369 Seiten. Die Seitenangaben folgen der gedruckten Nummerierung der vollständigen PDF-Ausgabe. In den einzeln bereitgestellten Auszügen tragen die dynamische Qualitätssicherung, Scrum und Extreme Programming jeweils eine um eins niedrigere Kapitelnummer.

Das Buch dient als methodische Grundlage. Die Gewichtung der Lernziele geht daraus nicht hervor. Die Angaben zur Beurteilung über GitHub stammen vom Verfasser. [Stand der Abgabe](release-plan.md)
