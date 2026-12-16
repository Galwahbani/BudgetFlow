# BudgetFlow

**BudgetFlow 1.0 · Prüfstand RC3 · 17.12.2026** · [Umfang und Versionsnachweis](docs/planning/release-plan.md) · [Prüfprotokoll](docs/testing/rc3.md) · [KI-Nutzung](docs/ki-nutzung.md)

Diese Fassung baut auf dem archivierten Stand `50e9ed6` auf. Sie enthält Korrekturen und neue Tests nach der Online-Beta V9 (`bba0227`). Der lokale Betrieb ist der Einstieg für die Bewertung. Die mitgelieferten Online-Funktionen lassen sich mit fiktiven Konten isoliert prüfen. RC3 bezeichnet den lokal getesteten Stand. Die Freigabe als v1.0 ist am Git-Tag und am erfolgreichen CI-Lauf für dessen Zielcommit erkennbar.

## Einstieg für die Bewertung

Die Beurteilung erfolgt nach Angaben des Verfassers anhand des GitHub-Projekts. Alle folgenden Nachweise sind innerhalb des Projektordners lesbar.

| Frage | Einstieg | Vertiefung |
|---|---|---|
| Welche Entscheidungen habe ich selbst getroffen? | [Sechs Entscheidungen mit Belegen](docs/eigenleistung.md) | [Persönliche Reflexion](docs/reflexion.md) · [KI-Einsatz und Arbeitsteilung](docs/ki-nutzung.md) |
| Warum steht ein Einkauf aus dem November oben auf der Dezemberseite? | [Bedienbeispiel mit Saldo](docs/current/user-guide.md) | [Datenabfrage und gezielte Gegenproben](docs/testing/gegenproben.md) |
| Warum sind 999,99 € von 1.000 € noch keine 100 %? | [Beispiel zur Anzeige](docs/current/user-guide.md) | [Berechnung](src/BudgetFlow.Application/Models.cs) · [Grenzwerttest](tests/browser/budget_boundary.py) |
| Wie wird aus einer Rückmeldung eine überprüfbare Änderung? | [Änderungsanalyse](docs/change-request.md) | [Anforderungen und Prüfungen](docs/traceability.md) · [Auswertung der Beta](docs/testing/feedback-aenderungen.md) |
| Welcher Stand wurde wie geprüft? | [Lokale Ergebnisse und Wiederholung](docs/testing/rc3.md) | [Abgrenzung zu CI und Betrieb](docs/planning/release-plan.md) · [Änderungsprotokoll](CHANGELOG.md) |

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
| Geplanter Abgabetermin | 18.12.2026 laut Projektplanung |

## Einstieg in die Projektunterlagen

Der [Kursbezug](docs/planning/kursbezug.md) führt von der Anforderung über Entwurf und Code bis zum Test. Die [Anleitung](docs/current/user-guide.md) enthält ein lokales Beispiel mit fiktiven Daten. Die [Beta-Befragung](docs/testing/beta-befragung.md) und der [technische Praxistest](docs/testing/praxistest.md) beantworten unterschiedliche Fragen. Die [Änderungsanalyse](docs/testing/feedback-aenderungen.md) erklärt am Beispiel eines Monatsbudgets die daraus abgeleiteten Entscheidungen.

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
- Gemeinsame Tooltips und Buchungsdatum im Format TT.MM.JJJJ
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

Die [Anforderungsdokumentation](docs/requirements/) beschreibt die lokale akademische Basis.
[Entwicklung bis V9](docs/evolution/evolution-overview.md) und
[heutige Anforderungen](docs/current/requirements.md) ergänzen diese Grundlage.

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
- [Aktuelle Betriebsarten, Architektur und Datenmodell](docs/current/architecture.md)
- [Bedienung mit Beispielbuchungen](docs/current/user-guide.md)
- [Planung und Abgabe](docs/planning/roadmap.md)
- [Übergabe für die Weiterentwicklung](BUDGETFLOW_HANDOVER.md)
- `src/` - Quellcode
- `tests/` - Automatisierte Tests
- `.github/workflows/` - CI-Konfiguration

## Installation und Ausführung

Voraussetzung ist das .NET-10-SDK.

Die Anwendung kann wie folgt erstellt werden:

```bash
dotnet restore BudgetFlow.slnx
dotnet build BudgetFlow.slnx -c Release --no-restore
dotnet test BudgetFlow.slnx -c Release --no-build
```

Für die erste Wiederherstellung ist eine NuGet-Paketquelle erforderlich. Das lokale Werkzeug `dotnet-ef` wird nur zur Arbeit an Migrationen benötigt und lässt sich dafür mit `dotnet tool restore` installieren.

### Anwendung starten

```bash
BudgetFlow__OnlineMode=false dotnet run --project src/BudgetFlow.Web -c Release --no-build --launch-profile https
```

Anschließend kann BudgetFlow im Browser unter
https://localhost:7103 geöffnet werden. Das HTTPS-Profil setzt ein lokales ASP.NET-Core-Entwicklungszertifikat voraus.

Beim ersten Start wird die lokale SQLite-Datenbank
automatisch angelegt und initialisiert.

Die Datenbankdatei wird nicht versioniert.
Nach dem Wiederherstellen der benötigten Abhängigkeiten
ist die Anwendung ohne Internetverbindung nutzbar.

### Bedienung

- Übersicht: Finanzübersicht eines auswählbaren Monats.
  Standardmäßig wird der aktuelle Monat angezeigt. Die Karte zeigt die drei zuletzt
  erfassten Buchungen über alle Monate. Sie öffnet die Liste, das Plus öffnet das
  Erfassungsformular. Der interaktive Saldoverlauf darunter folgt dem gewählten Monat.
- Transaktionen: Einnahmen und Ausgaben erfassen,
  anzeigen, bearbeiten, löschen und filtern.
- Kategorien: Eigene Kategorien verwalten.
- Budgets: Monatliche Gesamt- und Kategorie-Budgets
  festlegen und überwachen. Hinweise zu Einnahmen und Kategoriegrenzen
  lassen das Speichern zu.
- Auswertungen: Monatliche und jährliche Finanzdaten
  als Tabellen oder interaktive Diagramme anzeigen.
- Prognose: Zukünftige Einnahmen, Ausgaben und Salden
  anhand historischer Durchschnittswerte schätzen.
- Plan: Sparziele und tatsächliche Sparbeiträge verwalten; geplante
  Zuteilungen simulieren. Sparbeiträge ändern den Transaktionssaldo nicht.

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

Der [Entwurf der akademischen Basis](docs/design/ui-ux-design.md) bleibt erhalten.
Die [Ansichten von V9](docs/current/ui-ux-design.md) zeigen auch die mobile RTL-Darstellung.

## Projektstatus

**Bereitgestellte Online-Beta V9 · 15.12.2026 · `bba0227`**

[Produktionsnachweis](docs/evolution/production-v9.md) · [Prüfung der Übersicht](docs/evolution/dashboard-v9.md) · [Abgabeplan](docs/planning/release-plan.md)

Der Sichtschutz verbirgt Details auf der Übersicht für diesen Tab.
Die Werte bleiben im Seitenquelltext und auf anderen Seiten verfügbar.
Im einladungsgeschützten Testbetrieb sind ausschließlich fiktive Finanzdaten vorgesehen.
Die [Datenschutzprüfung](docs/datenschutz-interessenabwaegung.md) enthält offene Punkte.

Am 16.12.2026 wurden Dokumentation, Hilfe und Datenschutzhinweise überarbeitet.
Der [Test dieser Änderungen](docs/testing/documentation-v9.md) bezieht sich auf die Arbeitskopie.
Der [Abgabekandidat v1.0-rc3](docs/planning/release-plan.md) führt diesen Stand mit den Korrekturen im [Änderungsprotokoll](CHANGELOG.md) fort.

### Frühere Prüfstände

Die akademische Basis wurde anhand von 67 Akzeptanzkriterien und acht
Qualitätsanforderungen geprüft. V8 (`48d29a0`) wurde vor V9 am 15.12.2026 bereitgestellt.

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

- [Historischer Beta-Bericht bis V8](docs/evolution/beta-2026-12-15.md)
- [Traceability-Matrix](docs/traceability.md)
- [Änderungsanalyse](docs/change-request.md)
- [Persönliche Reflexion zur Entwicklung von BudgetFlow](docs/reflexion.md)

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

Im Stand v1.0-rc3 bestanden 132 Unit- und 96 Integrationstestfälle. Seit RC1 zählen fünf zuvor dem Integrationsprojekt zugeordnete Fälle zur Budgetplanung und zu Summen zum Unit-Projekt. Die Integrationstests prüfen unter anderem Datenbankgrenzen, die Löschwarteschlange und die Budgetrechnung nach erneutem Laden. Das [Prüfprotokoll](docs/testing/rc3.md) enthält Einzelergebnisse, Abdeckung und Browserbefunde.

Die früheren Berichte mit 53/25 Fällen und der Lauf mit 109/81 Fällen für V9 beziehen sich auf die damaligen Projektstände.

Ausführung:

    dotnet test BudgetFlow.slnx -c Release

Für die Browserprüfungen werden zusätzlich Python mit Playwright, Chromium und OpenSSL benötigt. Nach dem Release-Build startet der folgende Befehl für jeden Durchlauf eine temporäre HTTPS-Instanz auf der Loopback-Adresse und erzeugt bei Bedarf einen Einladungscode für die Testkonten.

    python3 -B tests/browser/run_all.py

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

## Qualitätsprüfung für v1.0-rc3

Bei 1.000 Buchungen blieben alle 40 gemessenen Antworten unter zwei Sekunden. Für UC-01 bis UC-09 liegen automatisierte Abläufe in Chrome, Playwright Firefox und Playwright WebKit vor. Die manuelle Wiederholung in den drei installierten Browsern bleibt offen. [Messwerte und Grenzen](docs/testing/rc3.md) · [Gegenproben zur Wirksamkeit der Tests](docs/testing/gegenproben.md)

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
vollständig ausgeführt. Die [Evolutionsübersicht](docs/evolution/evolution-overview.md) ordnet die späteren Prüfungen zu.

[Dokumentation der Qualitätsprüfungen](docs/testing/quality-tests.md)

## Continuous Integration

Die [lokalen RC3-Nachweise](docs/testing/rc3.md) sind getrennt von den [GitHub-Actions-Läufen für main](https://github.com/Galwahbani/BudgetFlow/actions/workflows/ci.yml?query=branch%3Amain) dokumentiert. Zum Prüfen eines Releases ist der Lauf für den exakten Zielcommit maßgeblich. Die folgenden Verweise gehören zu älteren Commits.

GitHub Actions überprüft Änderungen automatisch
bei Pushes auf main und bei Pull Requests.

Die CI-Pipeline kompiliert die Solution in der
Release-Konfiguration und führt sämtliche
Unit- und Integrationstests aus.

Die CI für `020cf00` war erfolgreich ([Run 49620683251](https://github.com/Galwahbani/BudgetFlow/actions/runs/49620683251)).
Die CI für V8 (`48d29a0`) war erfolgreich ([Run 49636702646](https://github.com/Galwahbani/BudgetFlow/actions/runs/49636702646)).

Die CI für V9 (`bba0227`) war erfolgreich ([Run 49655041004](https://github.com/Galwahbani/BudgetFlow/actions/runs/49655041004)).
Die Browserprüfungen werden separat ausgeführt.

- [CI-Dokumentation](docs/testing/continuous-integration.md)
- [GitHub Actions](https://github.com/Galwahbani/BudgetFlow/actions)
