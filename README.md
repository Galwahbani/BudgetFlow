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

## Geplanter Funktionsumfang

- Erfassung von Einnahmen und Ausgaben
- Bearbeitung und Löschung von Transaktionen
- Verwaltung von Kategorien
- Berechnung monatlicher und jährlicher Einnahmen, Ausgaben und Salden
- Filterung von Transaktionen
- Festlegung monatlicher Budgets
- Anzeige von Budgetüberschreitungen
- Grafische Auswertung der finanziellen Situation

Der Funktionsumfang und seine Priorisierung sind in der
[Anforderungsdokumentation](docs/requirements/) festgelegt.

## Geplante Technologien

| Technologie | Verwendungszweck |
|---|---|
| C# / .NET 10 | Programmiersprache und Entwicklungsplattform |
| ASP.NET Core Razor Pages | Weboberfläche |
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

Die bisherige Implementierung kann wie folgt erstellt werden:

```bash
dotnet restore
dotnet tool restore
dotnet build BudgetFlow.slnx
```

Die vollständige Start- und Bedienungsanleitung folgt nach
Fertigstellung der Benutzeroberfläche.

## Projektstatus

Das Projekt befindet sich in der Implementierungsphase.

- Requirements Engineering abgeschlossen (v0.1).
- Softwarearchitektur und Detailentwurf abgeschlossen (v0.2).
- .NET-Projektstruktur, Fachklassen und Finanzberechnungen implementiert.
- SQLite-Persistenz, Repositories und Initialmigration implementiert.
- Anwendungsservices implementiert.
- Benutzeroberfläche steht noch aus.
- Automatisierte Funktions- und Integrationstests stehen noch aus.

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
