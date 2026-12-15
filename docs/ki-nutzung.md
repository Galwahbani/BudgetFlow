# Einsatz generativer KI

## Verwendetes Werkzeug

ChatGPT (OpenAI)

## Art und Umfang der Nutzung

Generative KI wurde als unterstützendes Werkzeug im Rahmen
der Projektentwicklung eingesetzt.

Die bisherigen Einsatzbereiche umfassen:

- Unterstützung bei der Projektplanung und Strukturierung
- Diskussion technischer Lösungsansätze
- Hilfestellung bei der Einrichtung der Entwicklungsumgebung
- Entwurf und sprachliche Gestaltung der Projektdokumentation

## Beispielhafte Prompts

- Welche Technologien eignen sich für ein webbasiertes
  Haushaltsbuch mit C#?
- Wie lässt sich das Projekt sinnvoll strukturieren?
- Wie kann die Entwicklungsumgebung unter macOS
  eingerichtet und konfiguriert werden?

## Eigenleistung und Qualitätssicherung

Die Auswahl des Projektthemas und der Programmiersprache
sowie die Einrichtung und Überprüfung der Entwicklungsumgebung
wurden durch den Entwickler vorgenommen.

KI-generierte Vorschläge dienen als Arbeitsgrundlage.
Durchgeführte Prüfungen und Anpassungen werden dokumentiert.
Die vertiefte fachliche Prüfung erfolgt im weiteren Projektverlauf.

Die Verantwortung für die technischen Entscheidungen,
die Funktionsfähigkeit der Anwendung und die eingereichten
Projektartefakte liegt beim Entwickler.

Weitere Einsatzbereiche sowie durchgeführte Prüfungen
und Anpassungen werden im Projektverlauf ergänzt.

## Requirements Engineering

**Einsatzbereich:** Unterstützung bei der Erstellung, Strukturierung und Prüfung der Anforderungsartefakte sowie bei der Formulierung von Geschäftsregeln, Use Cases, User Stories und Akzeptanzkriterien. Unterstützung bei der Erstellung der PlantUML-Quelle und der automatisierten Konsistenzprüfungen.

**Beispielhafte Prompts:**

- Wie lassen sich die Anforderungen an BudgetFlow entsprechend Kapitel 2 des Kursbuchs dokumentieren?
- Wie können Use Cases und überprüfbare Akzeptanzkriterien aus den funktionalen Anforderungen abgeleitet werden?
- Wie lassen sich messbare Qualitätsanforderungen formulieren und nach MoSCoW priorisieren?

**Eigenleistung und Qualitätssicherung:** Auswahl des Projektthemas und Festlegung des Funktionsumfangs sowie der grundlegenden technischen und fachlichen Rahmenbedingungen. Eigenständige Einrichtung und Überprüfung der Entwicklungsumgebung, Durchführung automatisierter Konsistenzprüfungen, lokale Generierung des UML-Diagramms und Verwaltung der Projektartefakte mittels Git und GitHub. Die KI-generierten Vorschläge wurden gemeinsam überprüft und bei Bedarf angepasst.

## Softwarearchitektur und Detailentwurf

**Einsatzbereich:** KI-Unterstützung bei der Auswahl
und Begründung der Architektur, der Erstellung von ADRs,
der Formulierung von Entwurfsdokumenten sowie der
Erstellung von PlantUML-Quellen und des SQL-Referenzschemas.

**Beispielhafte Prompts:**

- Welche Architektur eignet sich für eine lokale
  Haushaltsbuch-Anwendung mit C# und SQLite?
- Wie lassen sich die zentralen Klassen und ihre
  Beziehungen entsprechend dem Kursbuch modellieren?
- Wie kann der Entwurf auf den Umfang eines
  individuellen Hochschulprojekts begrenzt werden?

**Eigenleistung und Qualitätssicherung:** Festlegung
der technischen Rahmenbedingungen, Entscheidung für
einen überschaubaren Projektumfang, lokale Generierung
der UML-Diagramme, Durchführung der Struktur- und
Syntaxprüfungen sowie Verwaltung der Änderungen
über Git und GitHub.

Der zunächst umfangreichere Entwurfsansatz wurde
auf Wunsch des Entwicklers vereinfacht, ohne die
bestehenden Architekturentscheidungen aufzugeben.
Die KI-generierten Entwürfe bilden die Grundlage
für die nachfolgende Implementierung und Überprüfung.


## Implementierung – bisheriger Stand

**Einsatzbereich:** KI-gestützte Erstellung von C#-Quellcode
für Fachklassen, Finanzberechnungen, Repository-Schnittstellen
und SQLite-Persistenz. Unterstützung bei der Einrichtung
von Entity Framework Core, Dependency Injection und Migrationen
sowie bei der Analyse von Git- und Formatierungsproblemen.

**Beispielhafte Arbeitsaufträge und Prompts (sinngemäß):**

- Fortsetzung der Implementierung anhand des vorhandenen
  Architektur- und Klassenentwurfs.
- Unterstützung bei der Behebung aufgetretener Git-Fehler.
- Überprüfung der Build- und Migrationsergebnisse.
- Überprüfung des aktuellen Dokumentationsstands.

**Eigenleistung und Qualitätssicherung:** Lokale Ausführung
der Entwicklungs- und Git-Befehle, Verwaltung der Branches
und Pull Requests sowie Durchführung der Build-Prüfungen.

Die Initialmigration wurde lokal in einer temporären
SQLite-Datenbank ausgeführt. Die erzeugten Tabellen und
die neun vordefinierten Kategorien wurden anhand der
Konsolenausgabe überprüft.

Die vollständige fachliche Prüfung der Implementierung
durch automatisierte Tests und die persönliche Vertiefung
des Quellcodes stehen noch aus.

### Anwendungsservices

KI-gestützte Erstellung der vier Anwendungsservices,
der Datentransferobjekte und der Eingabevalidierung
auf Grundlage des bestehenden Entwurfs.

Die Kompilierung wurde lokal erfolgreich durchgeführt.
Die funktionale Überprüfung durch automatisierte Tests
steht noch aus.

### Benutzeroberfläche und grafische Auswertungen

**Einsatzbereich:** KI-gestützte Erstellung von C#-,
Razor-, HTML- und JavaScript-Code für die Benutzeroberfläche,
Transaktionsverwaltung, Kategorienverwaltung,
Budgetverwaltung und finanzielle Auswertungen.
Unterstützung bei der lokalen Einbindung von Chart.js
sowie bei der Behebung von Validierungs- und
Kompilierungsproblemen.

**Beispielhafte Arbeitsaufträge und Prompts (sinngemäß):**

- Implementierung der Benutzeroberfläche anhand
  der bestehenden Anwendungsservices.
- Verbesserung der deutschen Datumsformate.
- Aufteilung der Transaktionsansicht.
- Ergänzung interaktiver Finanzdiagramme mit Tooltips.

**Eigenleistung und Qualitätssicherung:** Übernahme
und lokale Integration der KI-generierten Codevorschläge,
Durchführung der Build-Prüfungen sowie manuelle Prüfung
der Funktionen im Browser durch den Entwickler.

Die Verbesserung der Datumsdarstellung, die getrennten
Transaktionsansichten sowie interaktive Diagramme
wurden auf Anregung des Entwicklers umgesetzt.

Die systematische automatisierte Prüfung und die
abschließende fachliche Überprüfung stehen noch aus.

### Finanzprognose

**Einsatzbereich:** KI-Unterstützung bei der Spezifikation
von REQ-16 und BR-09, der Erstellung des Use Cases,
der User Story und der Akzeptanzkriterien sowie bei
der Implementierung der Prognoselogik und Benutzeroberfläche.

**Beispielhafte Arbeitsaufträge und Prompts (sinngemäß):**

- Erweiterung der Finanzübersichten um eine Finanzprognose.
- Berechnung zukünftiger Salden anhand historischer Daten.
- Darstellung der Prognose mit interaktiven Diagrammen.
- Integration in die bestehende Softwarearchitektur.

**Eigenleistung und Qualitätssicherung:** Die Erweiterung
wurde vom Entwickler vorgeschlagen. Die KI-generierten
Codevorschläge wurden lokal integriert, kompiliert und
durch den Entwickler im Browser geprüft.

Die Prognose verwendet einfache historische
Durchschnittswerte anstelle komplexer Vorhersagemodelle.

Die automatisierte Überprüfung der Berechnungen
erfolgt in der anschließenden Qualitätssicherungsphase.

## Qualitätssicherung – Unit-Tests

**Einsatzbereich:** KI-Unterstützung bei der Auswahl
geeigneter Testszenarien, der Erstellung von xUnit-Tests
und der Zuordnung zu Anforderungen und Geschäftsregeln.

**Eigenleistung und Qualitätssicherung:** Lokale
Integration und Ausführung der Testimplementierung
durch den Entwickler. Überprüfung der tatsächlichen
Konsolenausgaben und Dokumentation der Testergebnisse.

Alle 53 ausgeführten Unit-Tests waren erfolgreich.
Die Ergebnisse werden nicht mit einer vollständigen
Anforderungs- oder Quellcodeabdeckung gleichgesetzt.

## Qualitätssicherung – Integrationstests

**Einsatzbereich:** KI-Unterstützung bei der Erstellung
isolierter SQLite-Testdatenbanken, der Implementierung
von Integrationstests und der Auswahl fachlich
relevanter Testszenarien.

**Eigenleistung und Qualitätssicherung:** Lokale
Integration, Kompilierung und Ausführung der Tests
durch den Entwickler. Überprüfung der tatsächlichen
Testergebnisse anhand der Konsolenausgaben.

Alle 24 Integrationstests und alle 53 Unit-Tests
wurden erfolgreich ausgeführt.

Persönliche Finanzdaten wurden nicht verwendet.

## Continuous Integration

**Einsatzbereich:** KI-Unterstützung bei der Erstellung
des GitHub-Actions-Workflows und der CI-Dokumentation.

**Eigenleistung und Qualitätssicherung:** Einrichtung
des Workflows im Repository durch den Entwickler,
Ausführung über GitHub Actions und Überprüfung der
tatsächlichen Build- und Testergebnisse.

Die erste CI-Ausführung war erfolgreich.

## Externe Beta-Auswertung und Regression – 15.12.2026

**Werkzeug:** ChatGPT (OpenAI). Die KI hat den externen Testbericht
fachlich eingeordnet, Fehler von Erweiterungswünschen unterschieden,
Änderungsskripte für C#, Razor, JavaScript und Ressourcen erstellt,
xUnit- und Playwright-Tests vorbereitet, Konsolenausgaben ausgewertet
und Dokumentationsentwürfe erstellt.

**Beispielhafte Arbeitsaufträge (sinngemäß):** Zunächst die Gültigkeit
der Beta-Bedenken bewerten, ohne Änderungen vorzunehmen; anschließend
die bestätigten Korrekturen umsetzen und automatisiert testen.

**Nachvollziehbarkeit und Prüfung:** Die erzeugten Skripte wurden vom
Entwickler lokal ausgeführt. Eine falsche Annahme der KI über den
Ressourcenschlüssel `Category.Sonstige` führte zum kontrollierten
Abbruch von V3 vor der Änderung. V4 verwendete die getrennten Schlüssel
für sonstige Einnahmen und Ausgaben. V4, V5 und V6 wurden anschließend
anhand der tatsächlichen lokalen Build- und Testausgaben überprüft.
Die finalen Läufe ergaben 188 bestandene .NET-Tests, 140 bestandene
Standalone-Browserprüfungen und 17 bestandene Online-Szenarien.

Die KI hat keinen direkten Zugriff auf die lokale Entwicklungsumgebung
oder produktive Konten gehabt. Der Entwickler hat die Befehle ausgeführt;
KI-Vorschläge und diese Dokumentation bedürfen der fachlichen und
persönlichen Prüfung durch den Entwickler. Die Testquote ist kein
Nachweis vollständiger Abdeckung, Sicherheit oder Fehlerfreiheit.
CI und produktive Basisprüfung für `020cf00` sind erfolgreich abgeschlossen.

## Authentifizierungsvalidierung V8 – 15.12.2026

**Werkzeug:** ChatGPT (OpenAI). Die KI hat auf Grundlage der vorhandenen Authentifizierung und des externen Testberichts das Änderungsskript, mehrsprachige Ressourcen, Razor-/C#-/JavaScript-/CSS-Änderungen und einen erweiterten Playwright-Runner vorbereitet sowie die bereitgestellte Quellcode-Differenz und Testausgabe ausgewertet.

**Arbeitsaufträge (sinngemäß):** Richtige Fehlermeldungen am betroffenen Feld, Fokus/Scrollen und Erhalt nicht sensibler Eingaben; Live-Passwortregeln und Bestätigung; alle drei Sprachen; bestehende Einladung und generische Anmeldefehler beibehalten; automatisierte Regression ohne produktive Daten.

**Prüfung:** Der Entwickler hat die Skripte lokal ausgeführt. Tatsächliche Ergebnisse: 109 Unit-Tests, 79 Integrationstests, 23 Online-Szenarien bestanden, keine fehlgeschlagenen oder nicht ausgeführten Prüfungen. Die KI hat keinen direkten Zugriff auf die lokale Entwicklungsumgebung oder produktive Konten. Der Entwickler prüft Code, Entscheidungen und Dokumentation selbst. Die 140 früheren Browserprüfungen wurden in V8 nicht erneut ausgeführt. CI und produktive Freigabe von V8 stehen noch aus; keine vollständige Sicherheits- oder Barrierefreiheitsprüfung.
