# Änderungsprotokoll

Dieses Dokument enthält die wesentlichen Änderungen
des Softwareprojekts BudgetFlow.

## [Unreleased]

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
