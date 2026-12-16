# Abgabe und Freigabe · Stand 17.12.2026

**Nach Auskunft des Verfassers erhält der Prüfer Zugriff auf das GitHub-Projekt. Eine mündliche Prüfung findet nicht statt.** Die [Übersicht im Repository](../../README.md) führt zu [Eigenleistung](../eigenleistung.md), [Reflexion](../reflexion.md), [fachlichen Gegenproben](../testing/gegenproben.md) und [lokalen Ergebnissen](../testing/rc3.md). Die ZIP-Datei dient als gesonderte lokale Kopie.

Der [Prüfstand v1.0-rc3](../testing/rc3.md) baut auf RC1 und RC2 ab `50e9ed6c36684fffb90c166ea1448fcdcd065ec2` auf. Die Freigabe als v1.0 setzt für dieses Projekt einen erfolgreichen CI-Lauf für den konkreten Commit auf main und die Bestätigung des Versionswechsels voraus. Der Prüfstand bleibt zur Reproduktion im Commit dokumentiert. Der Git-Tag bezeichnet die freigegebene Fassung, sobald diese Schritte abgeschlossen sind.

Der Umfang schließt den lokalen Betrieb, die optionale Online-Beta und die [Erweiterungen EV-01 bis EV-11](../current/requirements.md) ein. CSV-Export (REQ-11) und wiederkehrende Buchungen (REQ-12) bleiben zurückgestellt.

Der lokale Start ist im [README](../../README.md) beschrieben. Die Unterlagen sind ohne Zugriff auf das private Repository lesbar. Für die erste Paketwiederherstellung werden das .NET-10-SDK und eine Paketquelle benötigt.

## Quellen und Verbindlichkeit

| Gegenstand | Beleg und Einordnung |
|---|---|
| Termin | Die Projektplanung nennt den **18.12.2026 um 23:59 Uhr MEZ**. Der Entwickler bestätigt diese Angabe aus seinen Unterlagen. Eine separate amtliche Terminbestätigung liegt der Fassung nicht bei. |
| Kursbezug | Das [Kursbuch von Kai Petersen](kursbezug.md) ist die fachliche Grundlage. Der [Anforderungskatalog](../requirements/constraints.md) dokumentiert die für BudgetFlow festgehaltenen Randbedingungen. |
| KI-Einsatz | Die Hochschulleitlinie verweist bei bewerteten Leistungen auf die jeweiligen Kurs- und Prüfungsregeln. Der genaue Umfang der Erlaubnis in dieser Veranstaltung ist offen. [Hochschule Flensburg, Leitfaden, Abschnitt 8](https://hs-flensburg.de/satzung/a/Leitfaden_KI-Nutzung_GER_v261014_FINAL.pdf#page=14) · [Offenlegung](../ki-nutzung.md) |
| Abgabeweg | GitHub-Zugriff gemäß Auskunft des Verfassers. Ob für die Beurteilung ein bestimmter Tag oder weitere Unterlagen verlangt werden, ist ohne gesonderte Aufgabenstellung offen. |

**V9** ist die bereitgestellte Beta. Die Tags in [CON-14](../requirements/constraints.md) dienen der Zuordnung von Projektständen. Die Freigabe des nächsten Stands erfolgt getrennt von einer Bereitstellung auf dem Server.

## Meilensteine

| Tag | Remote-Prüfung am 16.12.2026 | Bezug |
|---|---|---|
| v0.1 | `c413a07` | Anforderungen |
| v0.2 | `a82c9c6` | Architektur und Entwurf |
| v0.3 | `b15c942` | Implementierung |
| v0.9 | `bba0227` | Auf GitHub verifiziert. Die spätere Dokumentationsüberarbeitung ist in diesem Tag noch nicht enthalten. |
| v1.0 | Planvorgabe CON-14 | Die letzte dokumentierte Tag-Prüfung reicht bis v0.9. Der Entwickler hat v1.0 für das abgeschlossene Release reserviert. |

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

## Freigabeentscheidung

| Bereich | Ergebnis |
|---|---|
| Paket und Umfang | v1.0-rc3 ist der Prüfstand. Die akademischen Nachweise liegen im Git-Projekt. |
| Technische Prüfung | Release-Build, 228 .NET-Fälle, isolierte Browserläufe und 40 Zeitmessungen dokumentiert. Die manuelle Browserabnahme wurde für RC3 nicht wiederholt. |
| Persönliche Einordnung | Die [Reflexion](../reflexion.md) beruht auf der persönlichen Schilderung des Entwicklers. Die deutsche Bearbeitung und die ergänzenden Beispiele sind im [KI-Nachweis](../ki-nutzung.md) ausgewiesen. |
| Formale Abgabe | Die endgültige Freigabe zur Einreichung liegt beim Verfasser nach Abgleich der Kursvorgaben und des deutschen Wortlauts. |
| Repository und Betrieb | Ein Git-Tag v1.0 erfordert einen überprüften Zielcommit mit CI und eigener Freigabe. Ausgangsstand ist V9. Die [synthetische Migrationsprobe](../testing/rc3.md) prüft den Wechsel und die Rückkehr mit einer Testkopie. |

Die [Roadmap](roadmap.md) ordnet spätere Produktentscheidungen ein.
