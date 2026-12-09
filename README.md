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
- Deutschsprachige Benutzeroberfläche
- Responsive Benutzeroberfläche mit einheitlichem Design
- Heller und dunkler Darstellungsmodus
- Visuelle Budgetüberwachung mit Fortschrittsanzeigen
- Gemeinsame Tooltips und deutsche Kalenderauswahl
- Monatsauswahl auf der Startseite
- Farbige Kennzeichnung positiver, ausgeglichener und negativer Salden

Der Funktionsumfang und seine Priorisierung sind in der
[Anforderungsdokumentation](docs/requirements/) festgelegt.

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
dotnet run --project src/BudgetFlow.Web --launch-profile https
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

## Benutzeroberfläche und Design

BudgetFlow verwendet das Gestaltungskonzept Ocean Blue
mit eigener visueller Identität, einheitlichen
Finanzkarten und responsiver Navigation.

Die Benutzeroberfläche unterstützt einen hellen und
einen dunklen Darstellungsmodus.

Die Darstellungs- und Interaktionskonzepte sind im
[UI/UX-Entwurf](docs/design/ui-ux-design.md) dokumentiert.

## Projektstatus

Die funktionale Implementierung, die systematische
Akzeptanzprüfung und die Überprüfung der
Qualitätsanforderungen sind abgeschlossen.
Die externe Beta-Testphase und die finale
Freigabe stehen noch aus.

- Requirements Engineering abgeschlossen (v0.1).
- Softwarearchitektur und Detailentwurf abgeschlossen (v0.2).
- .NET-Projektstruktur, Fachklassen und Finanzberechnungen implementiert.
- SQLite-Persistenz, Repositories und Initialmigration implementiert.
- Anwendungsservices implementiert.
- Deutschsprachige Benutzeroberfläche implementiert.
- Interaktive Finanzdiagramme implementiert.
- Finanzprognose implementiert und manuell geprüft.
- Erste manuelle Funktionsprüfungen durchgeführt.
- 53 Unit-Tests und 25 Integrationstests erfolgreich ausgeführt.
- Continuous Integration mit GitHub Actions eingerichtet.
- UI/UX-Redesign aller sechs Hauptseiten abgeschlossen.
- Manuelle responsive und tastaturbezogene Prüfungen durchgeführt.
- Systematische Akzeptanzprüfung aller 67 Akzeptanzkriterien
  erfolgreich abgeschlossen.
- Monatsauswahl und farbige Saldodarstellung auf der
  Startseite implementiert und überprüft.
- Release-Build und alle 78 Regressionstests erfolgreich.
- Alle acht Qualitätsanforderungen erfolgreich überprüft.
- Browserkompatibilität in Safari, Chrome und Firefox bestätigt.
- Offline-Funktionalität und lokaler Zugriffsschutz überprüft.
- Performance-Test mit 1.000 Transaktionen erfolgreich.
- Externe Beta-Testphase und finale Freigabe stehen noch aus.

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

Die automatisierte Testsuite umfasst:

- 53 Unit-Tests für die Fachlogik.
- 25 Integrationstests für Anwendungsservices und SQLite.

Alle 78 Testfälle wurden erfolgreich ausgeführt.

Ausführung:

    dotnet test BudgetFlow.slnx

Die Integrationstests verwenden isolierte temporäre
SQLite-Datenbanken.

Weiterführende Dokumentation:

- [Unit-Tests](docs/testing/unit-tests.md)
- [Integrationstests](docs/testing/integration-tests.md)

## Akzeptanztests

Die 14 User Stories wurden anhand von 67
Akzeptanzkriterien systematisch überprüft.

- 65 Kriterien durch manuelle Funktionsprüfungen.
- Zwei Kriterien durch gezielte Integrationstests.
- 67 von 67 Kriterien bestanden.
- Keine festgestellten funktionalen Abweichungen.

Die manuellen Prüfungen erfolgten in einer isolierten
Testumgebung mit ausschließlich fiktiven Finanzdaten.

[Dokumentation der Akzeptanztests](docs/testing/acceptance-tests.md)

## Prüfung der Qualitätsanforderungen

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

Die Ergebnisse gelten für die dokumentierten
Prüfbedingungen und den vorgesehenen lokalen
Einzelnutzerbetrieb.

[Dokumentation der Qualitätsprüfungen](docs/testing/quality-tests.md)

## Continuous Integration

GitHub Actions überprüft Änderungen automatisch
bei Pushes auf main und bei Pull Requests.

Die CI-Pipeline kompiliert die Solution in der
Release-Konfiguration und führt sämtliche
Unit- und Integrationstests aus.

Die erste CI-Ausführung war erfolgreich.

- [CI-Dokumentation](docs/testing/continuous-integration.md)
- [GitHub Actions](https://github.com/Galwahbani/BudgetFlow/actions)
