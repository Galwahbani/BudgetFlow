# BudgetFlow

> Persönliche Finanzen einfach und übersichtlich verwalten.

## Projektbeschreibung

BudgetFlow ist ein webbasiertes Haushaltsbuch zur Erfassung,
Verwaltung und Auswertung persönlicher Einnahmen, Ausgaben
und monatlicher Budgets.

Die Anwendung richtet sich an Privatpersonen und Haushalte,
die einen besseren Überblick über ihre finanzielle Situation
erhalten möchten.

## Projektinformationen

| Eigenschaft | Beschreibung |
|---|---|
| Projektname | BudgetFlow |
| Entwickler | Ghaleb Al-Wahbani |
| Hochschule | Hochschule Flensburg |
| Studiengang | Wirtschaftsinformatik |
| Modul | Software Engineering |
| Dozent | Prof. Kai Petersen |
| Semester | WS 2026/2027 |
| Abgabetermin | 18.12.2026 |

## Projektziel

Ziel ist die Entwicklung einer kleinen, benutzerfreundlichen
und wartbaren Webanwendung zur Verwaltung persönlicher Finanzen.

Neben der technischen Umsetzung liegt der Schwerpunkt auf der
systematischen Anwendung der Methoden des Software Engineerings:
von der Anforderungsanalyse über Architektur und Detailentwurf
bis zur Implementierung, Qualitätssicherung und Evolution.

## Implementierter Funktionsumfang

- Erfassung von Einnahmen und Ausgaben
- Bearbeitung und Löschung von Transaktionen
- Verwaltung von Kategorien
- Berechnung monatlicher und jährlicher Einnahmen, Ausgaben und Salden
- Filterung von Transaktionen
- Festlegung monatlicher Budgets
- Anzeige von Budgetüberschreitungen
- Grafische Auswertung der finanziellen Situation
- Wechsel zwischen Tabellen- und Diagrammansicht
- Interaktive Diagramme mit Detailinformationen
- Finanzprognose für 3, 6 oder 12 Monate
- Benutzeroberfläche in Deutsch, Englisch und Arabisch (RTL), mit EUR als einziger Währung
- Responsive Benutzeroberfläche mit einheitlichem Design
- Heller und dunkler Darstellungsmodus
- Visuelle Budgetüberwachung mit Fortschrittsanzeigen
- Gemeinsame Tooltips und deutsche Kalenderauswahl
- Monatsauswahl auf der Startseite
- Drei zuletzt erfasste Transaktionen über alle Monate, Direkteinstieg
  ins Erfassungsformular und optionaler Sichtschutz auf der Übersicht (V9)
- Farbige Kennzeichnung positiver, ausgeglichener und negativer Salden
- Sparziele, Sparbeiträge, priorisierte Sparplanung und Simulation
- Mehrsprachige Betragseingabe und Prüfung übersetzter Standardkategorien
- Nicht blockierende Planungshinweise bei Budgetkonflikten
- Optionaler einladungsgeschützter Online-Betabetrieb mit Anmeldung,
  kontogetrennter Datenhaltung, JSON-Export und Kontolöschung
- Feldbezogene, mehrsprachige Validierung und Rückmeldungen bei Registrierung
  und Anmeldung (V8); bestehendes Einladungs- und Anmeldeverfahren bleibt erhalten

Die [Anforderungsdokumentation](docs/requirements/) beschreibt die
ursprüngliche lokale akademische Basis. Der zusätzliche Funktionsumfang
und der aktuelle Prüfstand des Entwicklungszweigs werden im
[Evolutionsbericht vom 15.12.2026](docs/evolution/beta-2026-12-15.md) abgegrenzt.

## Technologien

| Technologie | Verwendungszweck |
|---|---|
| C# / .NET 10 | Programmiersprache und Entwicklungsplattform |
| ASP.NET Core Razor Pages | Weboberfläche |
| Bootstrap | Responsive Gestaltung |
| Chart.js 4.5.1 | Interaktive Finanzdiagramme |
| Entity Framework Core | Datenzugriff |
| SQLite | Lokale Datenspeicherung |
| xUnit | Automatisierte Tests |
| PlantUML | UML-Modellierung |
| Git und GitHub | Versionsverwaltung |
| GitHub Actions | Kontinuierliche Integration |

## Projektstruktur

- `docs/requirements/` - Anforderungen
- `docs/architecture/` - Softwarearchitektur
- `docs/design/` - Detailentwurf
- `docs/testing/` - Testdokumentation
- `src/` - Quellcode
- `tests/` - Automatisierte Tests
- `.github/workflows/` - CI-Konfiguration

## Installation und Ausführung

Voraussetzung ist das .NET-10-SDK.

Die Anwendung kann wie folgt erstellt werden:

```bash
dotnet restore
dotnet tool restore
dotnet build BudgetFlow.slnx
```

### Anwendung starten

```bash
BudgetFlow__OnlineMode=false dotnet run --project src/BudgetFlow.Web --launch-profile https
```

Anschließend kann BudgetFlow im Browser unter
https://localhost:7103 geöffnet werden.

Beim ersten Start wird die lokale SQLite-Datenbank
automatisch angelegt und initialisiert.

Die Datenbankdatei wird nicht versioniert.
Nach dem Wiederherstellen der benötigten Abhängigkeiten
ist die Anwendung ohne Internetverbindung nutzbar.

### Bedienung

- Übersicht: Finanzübersicht eines auswählbaren Monats.
  Standardmäßig wird der aktuelle Monat angezeigt.
- Transaktionen: Einnahmen und Ausgaben erfassen,
  anzeigen, bearbeiten, löschen und filtern.
- Kategorien: Eigene Kategorien verwalten.
- Budgets: Monatliche Gesamt- und Kategorie-Budgets
  festlegen und überwachen.
- Auswertungen: Monatliche und jährliche Finanzdaten
  als Tabellen oder interaktive Diagramme anzeigen.
- Prognose: Zukünftige Einnahmen, Ausgaben und Salden
  anhand historischer Durchschnittswerte schätzen.
- Plan: Sparziele und tatsächliche Sparbeiträge verwalten; geplante
  Zuteilungen simulieren. Sparbeiträge ändern den Transaktionssaldo nicht.
- Budgets: Planungshinweise vergleichen Gesamtbudget, erfasste Einnahmen
  und Summe der Kategoriegrenzen, ohne das Speichern zu verbieten.

Geldbeträge: ungruppierte Eingaben mit höchstens zwei Dezimalstellen,
Komma oder Punkt sowie arabische Dezimalziffern; bei neu erfassten und
bearbeiteten Einzelbeträgen gilt eine Obergrenze von 1.000.000 EUR.
Gesamtsummen sind davon nicht auf 1.000.000 EUR begrenzt.

## Benutzeroberfläche und Design

BudgetFlow verwendet das Gestaltungskonzept Ocean Blue
mit eigener visueller Identität, einheitlichen
Finanzkarten und responsiver Navigation.

Die Benutzeroberfläche unterstützt einen hellen und
einen dunklen Darstellungsmodus.

Die Darstellungs- und Interaktionskonzepte sind im
[UI/UX-Entwurf](docs/design/ui-ux-design.md) dokumentiert.

## Projektstatus

V9 baut auf V8 (`48d29a0`) auf. Die [Dashboard-Erweiterung](docs/evolution/dashboard-v9.md)
ist für die lokale Anwendung und den optionalen Online-Modus vorgesehen.
Das Augensymbol blendet Finanzdetails auf der Übersicht für diesen Tab aus.
Die Daten bleiben im Seitenquelltext und auf anderen Seiten verfügbar.

Die akademische Basis wurde zuvor anhand von 67 Akzeptanzkriterien
und acht Qualitätsanforderungen geprüft. Die Online-Beta hat ergänzende
Rückmeldungen geliefert. Die daraus abgeleiteten Korrekturen sind lokal
implementiert und regressionsgeprüft. Laut Übergabe wurde V8 am
15.12.2026 bereitgestellt. Der Abgabeumfang und der v1.0-Tag
sind noch festzulegen.

| Lokale Prüfungen V5–V8 (jeweils letzter Lauf pro Gruppe) | Bestanden |
|---|---:|
| Unit-Tests | 109/109 |
| Integrationstests | 79/79 |
| Browser-Prüfungen im Standalone-Modus (V5, nicht in V8 wiederholt) | 140/140 |
| Online-Akzeptanzszenarien (V8) | 23/23 |

V8: 211 von 211 Prüfungen (.NET und Online-Szenarien) bestanden.
Zusammen mit den 140 früheren Standalone-Prüfungen ergibt sich ein
kumulativer Prüfumfang von 351 erfolgreichen Prüfungen bzw. Szenarien,
keine einzelne neu ausgeführte 351er-Suite. Wiederholte Tests werden
nicht doppelt gezählt. Keine Aussage über vollständige Abdeckung.

- [Aktueller Evolutions- und Prüfbericht](docs/evolution/beta-2026-12-15.md)
- [Traceability-Matrix](docs/traceability.md)
- [Änderungsanalyse](docs/change-request.md)
- [Reflexion (Entwurf zur persönlichen Prüfung)](docs/reflexion.md)

## Änderungsprotokoll

Siehe [CHANGELOG.md](CHANGELOG.md).

## KI-Nutzung

Die Nutzung generativer KI wird in
[docs/ki-nutzung.md](docs/ki-nutzung.md) dokumentiert.

## Akademische Grundlage

Die verwendeten Methoden und Notationen orientieren sich am
Kursbuch des Moduls Software Engineering:

*Software Engineering: An Introduction to Key Activities,
Processes, and Tools*, Hochschule Flensburg, WS 2026/2027.

## Automatisierte Tests

Die aktuelle automatisierte Testsuite umfasst 109 Unit-Tests und
81 Integrationstests. Alle 190 Testfälle bestanden für V9
in Release-Konfiguration. Die ursprünglichen Testberichte mit 53/25
Tests bleiben als historische Meilensteinnachweise erhalten.

Ausführung:

    dotnet test BudgetFlow.slnx

Die Integrationstests verwenden isolierte temporäre
SQLite-Datenbanken.

Weiterführende Dokumentation:

- [Unit-Tests](docs/testing/unit-tests.md)
- [Integrationstests](docs/testing/integration-tests.md)

## Akzeptanztests der akademischen Basis

Die 14 User Stories wurden anhand von 67
Akzeptanzkriterien systematisch überprüft.

- 65 Kriterien durch manuelle Funktionsprüfungen.
- Zwei Kriterien durch gezielte Integrationstests.
- 67 von 67 Kriterien bestanden.
- Keine festgestellten funktionalen Abweichungen.

Die manuellen Prüfungen erfolgten in einer isolierten
Testumgebung mit ausschließlich fiktiven Finanzdaten.

[Dokumentation der Akzeptanztests](docs/testing/acceptance-tests.md)

## Historische Prüfung der Qualitätsanforderungen

Alle acht definierten Qualitätsanforderungen wurden
systematisch unter den dokumentierten
Prüfbedingungen überprüft.

| Prüfbereich | Ergebnis |
|---|---|
| Qualitätsanforderungen | 8 von 8 bestanden |
| Must-Anforderungen | 6 von 6 bestanden |
| Should-Anforderungen | 2 von 2 bestanden |
| Browserkompatibilität | 27 von 27 Prüfungen bestanden |
| Offline-Funktionalität | 7 von 7 Prüfungen bestanden |
| Netzwerkprüfung | 53 lokale, keine externen Anfragen |
| Performance | 40 von 40 Messungen bestanden |

Der Performance-Test wurde mit 1.000 synthetischen
Transaktionen in einer isolierten lokalen
Testumgebung durchgeführt und am 09.12.2026
mit einem veröffentlichten Production-Build wiederholt.

Die maximale gemessene HTTP-Antwortzeit betrug
95,402 Millisekunden bei einer vorgegebenen
Obergrenze von 2.000 Millisekunden.

Die ergänzende Robustheitsprüfung der Auswertungen
umfasste elf erfolgreiche HTTP-Prüfungen.
Alle acht überprüften statischen CSS- und
JavaScript-Ressourcen wurden korrekt ausgeliefert.
Die 78 automatisierten Regressionstests bestanden.

Die Ergebnisse gelten für den damals geprüften Commit, die dokumentierten
Prüfbedingungen und den lokalen Einzelnutzerbetrieb. Die ursprüngliche
Performance- und Mehrbrowser-Messreihe wurde am 15.12.2026 nicht erneut
vollständig ausgeführt. Die ergänzenden aktuellen Prüfungen sind im
[Evolutionsbericht](docs/evolution/beta-2026-12-15.md) dokumentiert.

[Dokumentation der Qualitätsprüfungen](docs/testing/quality-tests.md)

## Continuous Integration

GitHub Actions überprüft Änderungen automatisch
bei Pushes auf main und bei Pull Requests.

Die CI-Pipeline kompiliert die Solution in der
Release-Konfiguration und führt sämtliche
Unit- und Integrationstests aus.

Die CI für `020cf00` war erfolgreich ([Run 49620683251](https://github.com/Galwahbani/BudgetFlow/actions/runs/49620683251)).
Die CI für V8 (`48d29a0`) war erfolgreich ([Run 49636702646](https://github.com/Galwahbani/BudgetFlow/actions/runs/49636702646)).

- [CI-Dokumentation](docs/testing/continuous-integration.md)
- [GitHub Actions](https://github.com/Galwahbani/BudgetFlow/actions)
