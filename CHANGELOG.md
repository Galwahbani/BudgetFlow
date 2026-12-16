# Änderungsprotokoll

Dieses Dokument enthält die wesentlichen Änderungen
des Softwareprojekts BudgetFlow.

## 1.0 · Prüfstand RC3 vom 17.12.2026

### Korrektur der Budgetauslastung

Die Prozentanzeige in RC2 konnte bei einem Limit von 1.000 € sowohl einen Cent vor als auch einen Cent nach Erreichen des Limits 100,0 % anzeigen. Der Geldbetrag und die Berechnung des Restbudgets waren korrekt.

- **Berechnung.** [BudgetStatusDto](src/BudgetFlow.Application/Models.cs) liefert die ungerundete Auslastung, die Warnstufe, die notwendige Anzahl von Nachkommastellen und einen auf 100 % begrenzten Balkenwert. Die Genauigkeit erhöht sich nur dann, wenn die übliche Rundung fälschlich genau 0, 80 oder 100 % anzeigen würde.
- **Darstellung.** [Startseite](src/BudgetFlow.Web/Pages/Index.cshtml) und [Budgetübersicht](src/BudgetFlow.Web/Pages/Budgets/Index.cshtml) verwenden dieselbe Logik und [sprachabhängige Formatierung](src/BudgetFlow.Web/MoneyDisplay.cs). Der Kreis passt die Schrift an. Beschriftung und zugänglicher Text melden auch Überschreitungen. Die Speicherung und der Betrag in Cent bleiben unverändert.
- **Regression.** Die [zwölf neuen Unit-Fälle](tests/BudgetFlow.UnitTests/BudgetUtilizationTests.cs) prüfen auch das Höchstlimit. Der [Browserfall](tests/browser/budget_boundary.py) reproduziert den alten Fehler und prüft Gesamt- und Kategorienbudgets in drei Sprachen. Bei 1.000 € Limit ergeben 999,99 €, 1.000 € und 1.000,01 € jetzt 99,999 %, 100,0 % und 100,001 %.

### Prüfung und Bereitstellung

- **[Lokaler Lauf](docs/testing/rc3.md).** 132 Unit- und 96 Integrationstestfälle bestanden. Vier Browserläufe mit je 36 Layoutkombinationen, 27 zusätzliche automatisierte Anwendungsfälle und alle 40 Zeitmessungen verliefen erfolgreich. Die manuelle Abnahme nach NFR-07 steht für RC3 aus.
- **[Migrationsprobe](tests/browser/rehearse_upgrade.py).** Zwei fiktive V9-Konten mit getrennten Finanzdaten durchliefen den Wechsel, einen Neustart und eine Rückkehr zu einer separaten V9-Testkopie. RC3 selbst fügt gegenüber RC2 keine Migration hinzu. Beim Wechsel von V9 werden die beiden in RC1 eingeführten Migrationen wirksam.
- **Unterlagen.** Die Anforderungen, Architektur, Anleitung, Nachweismatrix, Testdaten und KI-Dokumentation beschreiben den aktuellen Stand. Die früheren Messungen bleiben versionsbezogen erhalten. [Freigabeverfahren](docs/planning/release-plan.md)

## v1.0-rc2 · Lokale Prüffassung vom 16.12.2026

**Ausgangspunkt** ist das unveränderte Archiv v1.0-rc1. Die Dateien unter `src`, die Datenbankmigrationen, die .NET-Testprojekte und der GitHub-Workflow blieben unverändert. Neu sind prüfbare Beispiele zum eigenen Beitrag, ergänzende Browser- und Laufzeittests sowie Ergebnisse für den aktuellen Stand. [Prüfprotokoll](docs/testing/rc2.md) · [Freigabeplan](docs/planning/release-plan.md)

### Bewertung anhand des GitHub-Projekts

| Änderung | Grund und Ergebnis |
|---|---|
| [README](README.md) und [Kursbezug](docs/planning/kursbezug.md) | Die Bewertung erfolgt laut Verfasser über GitHub ohne mündliche Prüfung. Die zentralen Nachweise und die zugehörigen Tabellen sind im Projektordner erreichbar. Die ZIP-Datei ist eine zusätzliche lokale Kopie. |
| [Eigenleistung](docs/eigenleistung.md) | Die frühe Eingrenzung des Projekts und sechs Entscheidungen verbinden Anforderung, Alternative, Begründung und überprüfbare Folge. Die Darstellung trennt die persönliche Rückschau von den tatsächlichen Code- und Testbefunden. |
| [Reflexion](docs/reflexion.md) und [KI-Nachweis](docs/ki-nutzung.md) | Der deutsche Text greift die Korrektur des Dashboard-Vorschlags, die Abnahme, die Bewertung des Betaberichts und den Einsatz von KI auf. Die Dokumentation benennt die redaktionelle und technische Unterstützung. |
| [Nachverfolgung](docs/traceability.md) und [Übergabe](BUDGETFLOW_HANDOVER.md) | Anforderung, Implementierung, Prüfverfahren und Aussagegrenzen sind verknüpft. V8, V9, archiviertes Ausgangsprojekt, RC1 und RC2 bleiben getrennt. |

### Technische Prüfung

- **Release-Build und .NET.** Erneuter Aufbau aus lokal verfügbaren Paketen. 120 Unit- und 96 Integrationstestfälle bestanden ohne Auslassungen. Die [Ergebnistabelle](docs/testing/nachweise/Testergebnisse_RC2.tsv) und die Abdeckung wurden neu ermittelt. Die Zeilenabdeckung der Integration wird zusätzlich ohne Migrationsdateien ausgewiesen.
- **Wirksamkeit der Tests.** In einer separaten Kopie erhielt die Karte die Sortierung der Transaktionsliste. Die Budgetberechnung verglich nur die höchste Kategoriegrenze mit dem Gesamtlimit. Die [beiden Gegenproben](docs/testing/gegenproben.md) lösten die erwarteten Fehler aus. Die geänderten Varianten gehören nicht zur Anwendung.
- **NFR-01.** Das neue [Messskript](tests/performance/nfr01.py) erzeugt 1.000 Buchungen und fünf Budgets. Jede der vier Ansichten erhielt eine Aufwärmanfrage und zehn Messungen. Alle [40 Antworten](docs/testing/nachweise/Performance_RC2.tsv) erfüllten die Grenze von zwei Sekunden. Der höchste Wert lag bei 69,354 ms.
- **NFR-07.** Der neue [Vergleich](tests/browser/compatibility.py) prüft je einen Ablauf für UC-01 bis UC-09. Alle [27 automatisierten Abläufe](docs/testing/nachweise/Browser_RC2.tsv) in Chrome, Playwright Firefox und Playwright WebKit bestanden. Die manuelle Wiederholung im installierten Safari, Chrome und Firefox bleibt offen.
- **Regression.** Die Browserwahl in [run_all.py](tests/browser/run_all.py) und [dashboard.py](tests/browser/dashboard.py) ermöglicht denselben Testlauf mit vier Browserzielen. Chromium bleibt voreingestellt. Transaktionen, Sparplanung, Auswertungen, Übersicht und Konten bestanden in allen Läufen. Das [Protokoll](docs/testing/nachweise/Regression_RC2.tsv) umfasst je 36 Layoutkombinationen.

### Übergabe und Abgrenzung

Die Offline-Lesefassung wurde aus den aktualisierten Quellen erzeugt. Die lokalen Paketunterlagen enthalten die früheren Prüfergebnisse, die neuen Messungen, getrennte Dateivergleiche und Prüfsummen. Der Projektpatch bezieht sich auf den archivierten Projektordner von `50e9ed6` und schließt RC1 ein. Der Paketpatch setzt am entpackten RC1-Hauptordner an.

Für RC2 wurde kein Commit auf GitHub angelegt, kein Workflow ausgelöst, kein Tag gesetzt und keine Bereitstellung vorgenommen. V9 ist der letzte dokumentierte Produktionsstand. Die finale Bezeichnung v1.0 bleibt reserviert.

## v1.0-rc1 · Abgabekandidat vom 16.12.2026

Ausgangspunkt ist die archivierte Projektfassung `50e9ed6`. Die Änderungen betreffen die lokale Kopie. Die dokumentierte Online-Beta V9 läuft auf dem Stand `bba0227`. Die Kennzeichnung v1.0 ist für den abgeschlossenen Release reserviert. [Freigabeplan](docs/planning/release-plan.md)

### Fachlogik und Oberfläche

| Bereich | Bisheriges Verhalten | Änderung und Prüfung |
|---|---|---|
| Sparfortschritt · EV-05 | Bei 999,99 EUR von 1.000 EUR konnte die gerundete Anzeige 100 % erreichen. | [SavingsCalculator](src/BudgetFlow.Domain/SavingsCalculator.cs) begrenzt unvollständige Ziele auf 99,9 %. Anzeige, Balken und `aria-valuenow` verwenden denselben Wert. [Unit-Tests](tests/BudgetFlow.UnitTests/SavingsCalculatorTests.cs) |
| Zielabdeckung · NFR-06 | Die Razor-Seite summierte und verglich selbst. Der Text ließ das Startguthaben unerwähnt. | [Sparmodelle](src/BudgetFlow.Application/SavingsModels.cs) berechnen Deckung, Überschuss und Summen je Ziel und Plan. Die Hinweise in Deutsch, Englisch und Arabisch nennen Anfangsbestand und Beiträge. [Servicetest](tests/BudgetFlow.IntegrationTests/SavingsGoalServiceTests.cs) |
| Simulation · EV-05 | Ein ungültiger Simulationswert konnte eine andere Aktion verhindern. Nach einem Fehler fehlten die Eingaben. | Ein eigener [POST-Handler](src/BudgetFlow.Web/Pages/Plan/Index.cshtml.cs) prüft die Simulation. Das betreffende Formular bleibt nach einem Eingabefehler mit seinen Werten geöffnet. [Browserfall](tests/browser/savings_reports.py) |
| Jahresbericht · REQ-10/13 | Fehlende Monate erschienen als Nullen in der Tabelle und als Lücken im Diagramm. | Die [Jahrestabelle](src/BudgetFlow.Web/Pages/Reports/Index.cshtml) verwendet dieselben Monatsdaten wie das Diagramm. Ausgleichende Buchungen ergeben weiterhin 0,00 EUR. |
| Monatsgrenzen · REQ-06 | Der Januar 0001 kollidierte mit der Prüfung auf den Standardwert. Der Dezember 9999 war in der Übersicht gesperrt. | [ReportingPeriod](src/BudgetFlow.Application/ReportingPeriod.cs) vereinheitlicht die Grenzen einschließlich beider Randmonate. [SQLite-Prüfung](tests/BudgetFlow.IntegrationTests/DashboardServiceTests.cs) und [Browserfall](tests/browser/transactions.py) |
| Arabische Ansicht · EV-07 | Beschriftung und Datenpunkte hatten unterschiedliche Zeitrichtungen. | Die [Zeitachse](src/BudgetFlow.Web/Pages/Shared/_FlowChart.cshtml) beginnt in jeder Sprache links. Der umgebende arabische Text folgt der Leserichtung von rechts nach links. [Layoutprüfung](tests/browser/dashboard.py) |

### Transaktionen und Daten in der Navigation

- **REQ-03.** Beim Bearbeiten ermittelt das [Seitenmodell](src/BudgetFlow.Web/Pages/Transactions/Index.cshtml.cs) die Buchungsart aus der gespeicherten Transaktion. Es bietet passende Kategorien auch nach einem Eingabefehler an. Der Anwendungsdienst kontrolliert die Zuordnung weiterhin.
- **REQ-04.** Die erste Löschaktion zeigt Datum, Kategorie, Betrag und Beschreibung. Erst die bestätigte POST-Anfrage entfernt die Buchung. Die [Browserprüfung](tests/browser/transactions.py) deckt Abbruch und Bestätigung auch ohne JavaScript ab.
- **REQ-09.** Die Suche und die Sparsimulation übertragen Eingaben im Formularinhalt. Das geschützte Sitzungscookie hält für die Transaktionsliste höchstens eine Suche bis 256 Zeichen. Eine zufällige Referenz ermöglicht Neuladen und Sprachwechsel. Die Konto-ID ist Teil des Vergleichs. Der Test kombiniert Suche, Typ, Zeitraum und Kategorie und entfernt die Filter anschließend einzeln.
- **Protokollierung.** Die Anwendung begrenzt die Diagnoseausgabe für HTTP-Anfragen und Modellbindung. Die [Speicherhinweise](docs/datenschutz-interessenabwaegung.md) erläutern die Lebensdauer der Werte und die getrennte Behandlung vorgelagerter Server.

### Kontodienste und Datenbankmigrationen

| Baustein | Änderung | Nachweis |
|---|---|---|
| JSON-Export | [FinancialExport](src/BudgetFlow.Infrastructure/FinancialExport.cs) prüft den Dateipfad und liest die fünf Finanztabellen in einer Transaktion. Der Profilhandler verwendet die Schnittstelle aus Application. | [Export, Beträge und Kontentrennung](tests/browser/account.py) |
| Kontolöschung | Die Identität und ein Auftrag in `PendingAccountCleanups` werden in derselben Transaktion geändert. Ein Fehler beim Speichern des Auftrags bewirkt ein Rollback. Die [Kontomigration](src/BudgetFlow.Infrastructure/Migrations/Accounts/20261216215000_AddPendingAccountCleanups.cs) speichert nur die ID. | [Fehlerfälle und Wiederholung](tests/BudgetFlow.IntegrationTests/AccountDataTests.cs) |
| Restdateien | Nach dem Commit entfernt der Dienst Datenbank, SQLite-Begleitdateien, Profilbild und temporäres Bild. Bei Dateifehlern versucht der [Hintergrunddienst](src/BudgetFlow.Web/Services/AccountCleanupWorker.cs) die Bereinigung beim Start und alle fünf Minuten. Aktive Konten sind von der Bereinigung ausgeschlossen. | [Sequenzdiagramm](docs/current/diagrams/delete.svg) · [Grenzen bei Altdaten](docs/current/data-model.md) |
| Finanzdaten | Die [Finanzmigration](src/BudgetFlow.Infrastructure/Migrations/20261216214900_ValidateFinancialWrites.cs) ergänzt SQLite-Trigger für ganze Cent, Monatsanfang und Ausgabenkategorien. Die Repositories übersetzen konkurrierende Duplikate in verständliche Fehlermeldungen. | [Schreibgrenzen, Aktualisierung einer bestehenden Datenbank und konkurrierende Zugriffe](tests/BudgetFlow.IntegrationTests/DatabaseConstraintTests.cs) |

### Prüfungen und Abgabeunterlagen

- **Testzuordnung.** Fünf Fälle aus `BudgetPlanningWarningTests` wechselten in das Unit-Projekt. Der neue [Integrationstest](tests/BudgetFlow.IntegrationTests/BudgetServiceTests.cs) prüft nach erneutem Laden der Daten 500 EUR Restbudget, −2.750 EUR Saldo sowie Planungslücken von 3.250 und 1.500 EUR.
- **Ausführung.** 120 Unit- und 96 Integrationstestfälle bestanden. Das Prüfprotokoll im RC1-Paket dokumentiert die getrennten Coverlet-Messungen und die [Chromium-Prüfungen](tests/browser/run_all.py). Die 36 Layoutkombinationen gehören zur Dashboard-Prüfung.
- **Anforderungen und Entwurf.** [EV-01 bis EV-11](docs/current/requirements.md) erhielten konkrete Abnahmeszenarien. Die [Matrix](docs/traceability.md) verbindet sie mit den Tests. Drei aktuelle PlantUML- und SVG-Paare wurden überarbeitet. Hinweise im historischen Entwurf erklären die Abweichungen beim Speichern und bei fehlenden Prognosedaten.
- **Erfahrungen und Hilfsmittel.** Die [Reflexion](docs/reflexion.md) beruht auf einer persönlichen englischen Schilderung. Der [KI-Nachweis](docs/ki-nutzung.md) erläutert Übersetzung, Bearbeitung und technische Unterstützung. Die Datenschutzdokumentation unterscheidet Einladungen über Apps Script, Konten, Befragung und Auswertung.
- **Paket.** Die Lesefassung wurde aus den aktuellen Quellen erzeugt. Das Paket enthält die frühere Prüfung als historischen Nachweis, aktuelle Einzelergebnisse, Dateivergleich und Prüfsummen. Der separate Git-Patch bezieht sich auf den entpackten Hauptordner des Ausgangspakets.

## Archivierter Ausgangsstand · `50e9ed6`

- [Beta-Befragung](docs/testing/beta-befragung.md) und [technischen Einzelbericht](docs/testing/praxistest.md) getrennt ausgewertet. Das [Budgetbeispiel](docs/testing/feedback-aenderungen.md) verbindet Empfehlungen, Entscheidungen und Tests.
- [Kursbezug](docs/planning/kursbezug.md) mit der vollständigen Buchausgabe abgeglichen und den Stand der Projektmeilensteine aktualisiert.

- Bedienung, Architektur, Datenmodell, Testzuordnung und Übergabe auf V9 abgestimmt.
- Hilfe zur Transaktionskarte, zum Sichtschutz und zur Kontolöschung sowie
  Entwurfskennzeichnung der Datenschutzhinweise in DE, EN und AR überarbeitet.
- [Prüfung der Dokumentationsänderungen](docs/testing/documentation-v9.md)

## Online-Beta V9 · 15.12.2026 · `bba0227`

### Übersicht

- Die drei zuletzt erfassten Transaktionen erscheinen unabhängig von der
  Monatsauswahl. Die Karte öffnet die Liste, die Plus-Schaltfläche das Formular.
- Der interaktive Saldoverlauf folgt direkt unter der Karte. Budgets und
  Ausgabendiagramm behalten ihren Monatsbezug.
- Das Augensymbol blendet Finanzdetails auf der Übersicht aus. Nur die
  Einstellung wird für den Tab gespeichert. Keine Datenbankmigration.
- [Änderungsumfang und Prüfung](docs/evolution/dashboard-v9.md)
- [CI 49655041004](https://github.com/Galwahbani/BudgetFlow/actions/runs/49655041004) erfolgreich.
  [Produktionswechsel bestätigt](docs/evolution/production-v9.md).

## Online-Beta V8 · 15.12.2026 · `48d29a0`

### Authentifizierungs-UX

- Feldbezogene serverseitige Fehlermeldungen, Eingabemarkierung, Fokus und
  Scrollen zur ersten fehlerhaften Eingabe; mehrere unabhängige Fehler gemeinsam.
- Benutzernamen bei Fehlern im Formular erhalten; Passwort, Bestätigung und
  Einladungscode nach Serverablehnung nicht erneut ausgeben oder speichern.
- Live-Prüfung der fünf Passwortregeln, Passwortbestätigung, zugängliche
  Fehlerzuordnung und Übersetzungen in DE/EN/AR.
- Registrierungserfolg als Hinweis; generische Anmeldefehler bleiben erhalten.
- Einladungsprüfung vor Kontooperationen, Identity und Kontosperren unverändert;
  keine neue Datenbankmigration.
- V8 lokal: 109 Unit-Tests, 79 Integrationstests, 23 Online-Szenarien bestanden
  (211/211; keine fehlgeschlagenen oder nicht ausgeführten Prüfungen).
  Nachtrag: [CI für `48d29a0`](https://github.com/Galwahbani/BudgetFlow/actions/runs/49636702646)
  erfolgreich, Bereitstellung laut Übergabe am 15.12.2026.

## Online-Beta bis V7 · 15.12.2026 · `020cf00`

### Beta-Korrekturen und Regression

- Gemeinsamer Parser `MoneyInput` für Dezimalkomma, Dezimalpunkt und
  arabische/persische Ziffern; keine Tausendertrennzeichen in Eingaben.
- Sprachabhängige EUR- und Prozentdarstellung über `MoneyDisplay` und
  entsprechende JavaScript-Formatierung.
- Prüfung übersetzter Namen vordefinierter Kategorien beim Anlegen und
  Umbenennen; getrennt nach Einnahmen und Ausgaben.
- Obergrenze von 1.000.000 EUR pro neu erfasstem bzw. bearbeitetem
  Einzelbetrag; keine automatische Änderung bestehender Daten.
- Getrennte Darstellung tatsächlicher Sparbeträge, Zielabdeckung und
  Überschuss; inaktive Sparraten abgeschlossener Ziele gekennzeichnet.
- Nicht blockierende Hinweise zu Gesamtbudget, erfassten Einnahmen und
  Summe der Kategoriegrenzen; bestehende Budgetstatuslogik bleibt erhalten.
- Erläuterung unklarer Zieldaten und Abgrenzung des Prognosesaldos von
  Sparzuteilungen; Prognosealgorithmus unverändert.
- Lokale Regression: 109 Unit- und 79 Integrationstests, 140
  Standalone-Browserprüfungen (davon 84 Layoutprüfungen) sowie 17
  Online-Akzeptanzszenarien bestanden. Keine fehlgeschlagenen oder
  übersprungenen .NET-Tests, keine fehlgeschlagenen Browserprüfungen.
- Keine neue Datenbankmigration durch diese Korrekturen.
- [Evolutions- und Prüfbericht](docs/evolution/beta-2026-12-15.md).
  `020cf00`: CI erfolgreich (Run 49620683251); produktiv bereitgestellt
  am 15.12.2026, 20:17 MEZ; Basisprüfungen erfolgreich.

## Frühere Entwicklung nach v0.3

### Benutzeroberfläche und Design (#45)

- Einführung der visuellen Identität Ocean Blue
  mit eigenem BudgetFlow-Logo.
- Einheitliches responsives Layout mit Seitennavigation.
- Unterstützung des hellen und dunklen Darstellungsmodus
  mit Speicherung der Benutzereinstellung.
- Neugestaltung aller sechs Hauptseiten.
- Finanzübersicht mit Vergleichsbalken und Ringdiagramm.
- Kompakte Transaktionsfilter und Zeitraumvorauswahl.
- Einblendbare Formulare für Kategorien und Budgets.
- Einheitliche symbolbasierte Aktionsschaltflächen
  und zentrale Tooltips.
- Deutsche Datumseingabe mit nativer Kalenderauswahl.
- Budgetkarten mit prozentualer Auslastung
  und visuellen Warnschwellen.
- Kompakte Tabellen- und Diagrammumschaltung.
- Anpassung der Finanzdiagramme an den Darstellungsmodus.
- Direkte Auswahl der Prognosezeiträume.
- Responsive Optimierung für mobile Endgeräte.
- Berücksichtigung reduzierter Bewegungseffekte.

### Qualitätssicherung

- Manuelle visuelle Überprüfung aller sechs Hauptseiten.
- Responsive Prüfung anhand repräsentativer Bildschirmgrößen.
- Manuelle Prüfung der Tastaturnavigation und Tooltips.
- Korrektur der Datumseingabe und Kalenderinteraktion.
- Erfolgreicher Build in der Release-Konfiguration.
- Erfolgreiche Regressionstests: 77 von 77 Testfällen.
- Keine fehlgeschlagenen oder übersprungenen Tests.
- Dokumentation des UI/UX-Entwurfs.

### Systematische Akzeptanzprüfung

- Einrichtung einer isolierten Testumgebung mit
  separater SQLite-Datenbank.
- Überprüfung aller 14 User Stories und 67 Akzeptanzkriterien.
- Erfolgreiche Prüfung aller 67 Akzeptanzkriterien.
- Erweiterung der Startseite um eine Monats- und Jahresauswahl.
- Farbige Darstellung positiver, ausgeglichener und negativer
  Monatssalden.
- Erfolgreiche Überprüfung beider UI-Verbesserungen.
- Parametrisierung des Integrationstests für ungültige
  Kombinationen von Transaktionstyp und Kategorie.
- Erweiterung der automatisierten Testsuite auf 78 Testfälle.
- Erfolgreicher abschließender Release-Build.
- 53 Unit-Tests und 25 Integrationstests bestanden.
- Dokumentation der systematischen Akzeptanzprüfung.

### Systematische Prüfung der Qualitätsanforderungen (#49)

- Statische Überprüfung der Projektstruktur und Wartbarkeit.
- Separate Ausführung der acht Tests zur Finanzberechnung.
- Überprüfung der spezifizierten Navigationswege.
- Prüfung der Datenpersistenz nach einem Neustart.
- Überprüfung des lokalen Zugriffsschutzes.
- Analyse von 53 lokalen HTTP-Anfragen ohne externe Anfragen.
- Erfolgreiche Prüfung der sieben Offline-Funktionen.
- Browserkompatibilität in Safari, Chrome und Firefox
  anhand von insgesamt 27 Prüfungen bestätigt.
- Einrichtung einer isolierten Performance-Testumgebung
  mit 1.000 synthetischen Transaktionen und fünf Budgets.
- Erfolgreiche Durchführung aller 40 gültigen Performance-Messungen.
- Maximale HTTP-Antwortzeit von 67,776 Millisekunden.
- Alle acht Qualitätsanforderungen bestanden.
- Dokumentation der Prüfverfahren und Ergebnisse.
- Identifikation eines Verbesserungspunkts bei der
  Behandlung eines fehlenden ViewMode-Parameters.

### Robustheitskorrektur und Production-Nachprüfung (#50)

- Korrektur der Behandlung fehlender, leerer und
  ungültiger ViewMode-Parameter.
- Verwendung der Tabellenansicht als Standard.
- Erfolgreiche Durchführung von elf HTTP-Robustheitsprüfungen.
- Erfolgreiche interaktive Prüfung der Auswertungen.
- Identifikation einer Abweichung bei statischen
  Webressourcen im unveröffentlichten Production-Betrieb.
- Umstellung der Testumgebung auf einen veröffentlichten Build.
- Erfolgreiche Prüfung aller acht angeforderten
  CSS- und JavaScript-Ressourcen.
- Erneute Durchführung von 40 Performance-Messungen.
- Maximale HTTP-Antwortzeit von 95,402 Millisekunden
  bei einer Anforderungsgrenze von 2.000 Millisekunden.
- Erfolgreicher Release-Build und 78 Regressionstests.
- Erneute visuelle Prüfung der Browser-Druckansicht.
- Ergänzung der Qualitätsprüfungsdokumentation.

## [v0.3] - 2026-12-04

### Implementierung

- Einrichtung der .NET-10-Projektstruktur gemäß Architekturentwurf (#25).
- Implementierung der Fachklassen und Geldbetragsvalidierung (#26).
- Implementierung der Saldo- und Budgetberechnungen (#26).
- Implementierung der Repository-Schnittstellen und SQLite-Persistenz (#27).
- Einrichtung von Entity Framework Core und Dependency Injection.
- Initialmigration mit neun vordefinierten Kategorien.
- Implementierung der vier Anwendungsservices (#28).
- Eingabevalidierung und Datentransferobjekte (DTOs).
- Implementierung der deutschsprachigen Razor-Pages-Oberfläche (#29).
- Automatische Initialisierung der lokalen SQLite-Datenbank.
- Transaktionsverwaltung mit kombinierbaren Filtern.
- Verwaltung vordefinierter und eigener Kategorien.
- Monatliche Gesamt- und Kategorie-Budgets.
- Monatliche und jährliche Finanzübersichten.
- Getrennte Ansichten für Transaktionserfassung und Transaktionsliste.
- Deutsche Datums- und Währungsformate.
- Interaktive Finanzdiagramme mit lokal eingebundenem Chart.js.
- Wechsel zwischen Tabellen- und Diagrammansicht.
- Interaktive Tooltips mit Kategorien, Beträgen und Anteilen.
- Erweiterung um die Finanzprognose (REQ-16, #37).
- Berechnung historischer monatlicher Durchschnittswerte.
- Prognosezeiträume von 3, 6 und 12 Monaten.
- Darstellung monatlicher und kumulierter Prognosesalden.
- Interaktive Prognosediagramme und tabellarische Darstellung.
- Behandlung unzureichender historischer Daten.

### Qualitätssicherung

- Einrichtung der Continuous Integration mit GitHub Actions (#43).
- Automatisierter Release-Build auf einem Ubuntu-Runner.
- Erfolgreiche CI-Ausführung aller 77 automatisierten Tests.
- Dokumentation des CI-Prozesses.

- Einrichtung des SQLite-Integrationstestprojekts (#41).
- Implementierung von sechs Integrationstestklassen
  mit insgesamt 24 Testfällen.
- Verwendung isolierter temporärer SQLite-Datenbanken.
- Erfolgreiche Ausführung aller 77 automatisierten Tests.
- Dokumentation der Integrationstests und Testergebnisse.

- Einrichtung des xUnit-Testprojekts (#39).
- Implementierung von sechs Unit-Testklassen
  mit insgesamt 53 Testfällen.
- Erfolgreiche Ausführung aller 53 Unit-Tests.
- Dokumentation der Teststrategie und Testergebnisse.

- Erfolgreiche Kompilierung der vier .NET-Projekte.
- Erfolgreiche Ausführung der Initialmigration in einer temporären Datenbank.
- Überprüfung der erzeugten Tabellen, Indexdefinitionen und Kategorien.
- Erfolgreiche Initialisierung der Anwendungsdatenbank.
- Erfolgreiche SQLite-Integritätsprüfung.
- Erste manuelle Funktionsprüfungen der Benutzeroberfläche.
- Manuelle Prüfung der Finanzübersichten und Diagramme.
- Erste manuelle Funktionsprüfung der Finanzprognose.
- Systematische Akzeptanztests und die Überprüfung
  der Qualitätsanforderungen stehen noch aus.

## [v0.2] – Architektur und Detailentwurf

### Architektur
- Geschichteter modularer Monolith mit vier Projekten.
- Fünf Architecture Decision Records (ADR).
- UML-Komponenten- und Verteilungsdiagramm.

### Detailentwurf
- UML-Klassendiagramm und Entwurfsprinzipien.
- Sequenzdiagramme für UC-01 und UC-08.
- Relationales Datenmodell und SQLite-Referenzschema.

### Qualitätssicherung
- Syntaxprüfung der PlantUML-Diagramme.
- Prüfung der Architektur- und Schnittstellen-IDs.
- Erfolgreiche Ausführung des SQL-Referenzschemas
  in einer In-Memory-Datenbank.


## [v0.1] – Requirements Engineering

### Hinzugefügt

#### Projektinitialisierung

- Initialisierung des lokalen Git-Repositories.
- Einrichtung der grundlegenden Projektstruktur.
- Konfiguration des .NET-10-SDKs mittels global.json.
- Erstellung der Git-Ignore-Konfiguration.
- Erstellung der initialen Projektdokumentation.
- Erstellung der Dokumentation zur KI-Nutzung.
- Einrichtung des privaten GitHub-Repositories.
- Einrichtung von GitHub Issues, Labels, Meilensteinen
  und einem GitHub-Projektboard.

#### Requirements Engineering (LZ1)

- Definition der Produktvision und Zielgruppe.
- Identifikation der Stakeholder und Nutzerrollen.
- Analyse der vier Kontextfacetten und Systemgrenzen.
- Spezifikation von 15 funktionalen Anforderungen.
- Definition von vier Epics und acht Geschäftsregeln.
- Modellierung von acht Use Cases.
- Erstellung des UML-Use-Case-Diagramms mit PlantUML.
- Ausarbeitung der Standard- und Alternativszenarien.
- Definition von 13 User Stories und 61 Akzeptanzkriterien.
- Spezifikation von acht messbaren Qualitätsanforderungen.
- Dokumentation von 15 Randbedingungen.
- Priorisierung der Anforderungen nach MoSCoW.
- Erstellung einer Übersicht der Anforderungsartefakte.

#### Qualitätssicherung

- Automatisierte Prüfung der Eindeutigkeit von IDs.
- Prüfung der Anforderungsabdeckung durch Use Cases
  und User Stories.
- Prüfung der Konsistenz der MoSCoW-Prioritäten.
- Syntaktische Prüfung der PlantUML-Quelle.
- Visuelle Kontrolle des Use-Case-Diagramms.

### Abgrenzung

Dieser Meilenstein enthält die Anforderungsbasis
für die weitere Entwicklung von BudgetFlow.

Eine ausführbare Anwendung ist noch nicht Bestandteil
dieses Releases. Architektur, Detailentwurf,
Implementierung und Softwaretests folgen in den
nachfolgenden Meilensteinen.
