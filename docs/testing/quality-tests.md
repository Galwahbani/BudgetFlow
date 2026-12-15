# Prüfung der Qualitätsanforderungen – BudgetFlow

> Historischer Prüfbericht zum jeweils angegebenen Stand. Aktuelle lokale Regression vom 15.12.2026: [Evolutions- und Prüfbericht](../evolution/beta-2026-12-15.md). Die damaligen Messreihen werden nicht als neu ausgeführt dargestellt.

## 1. Ziel

Systematische Überprüfung der acht definierten
nichtfunktionalen Qualitätsanforderungen.

Grundlage:
[Qualitätsanforderungen](../requirements/quality-requirements.md).

Zugehöriges GitHub Issue: #49.

## 2. Testumgebung

- Prüfdatum: 07.12.2026
- Ausgangsrevision: 48f5a04
- Betriebssystem: macOS
- Laufzeitumgebung: .NET 10.0.15
- Isolierte Testumgebung mit fiktiven Finanzdaten

## 3. Prüfergebnisse

| ID | Qualitätsmerkmal | Priorität | Ergebnis |
|---|---|---|---|
| NFR-01 | Performance | Should | Bestanden |
| NFR-02 | Benutzbarkeit | Must | Bestanden |
| NFR-03 | Datenpersistenz und Zuverlässigkeit | Must | Bestanden |
| NFR-04 | Datenschutz | Must | Bestanden |
| NFR-05 | Lokaler Zugriffsschutz | Must | Bestanden |
| NFR-06 | Wartbarkeit | Must | Bestanden |
| NFR-07 | Browserkompatibilität | Should | Bestanden |
| NFR-08 | Testbarkeit | Must | Bestanden |

## 4. Prüfnachweise

### QT-01 – Wartbarkeit (NFR-06)

Die Projektstruktur, Projektverweise und die
Implementierung der fachlichen Berechnungslogik
wurden statisch überprüft.

- Domain besitzt keine Projekt- oder Paketabhängigkeiten.
- Application referenziert Domain.
- Infrastructure referenziert Application und Domain.
- Die konkrete SQLite-Persistenz liegt in Infrastructure.
- Web referenziert Application und Infrastructure.
- FinancialCalculator arbeitet unabhängig von
  Benutzeroberfläche und konkreter Datenbanktechnologie.

Ergebnis: Bestanden.

### QT-02 – Testbarkeit (NFR-08)

Die acht Testfälle der Klasse FinancialCalculatorTests
wurden separat in Release-Konfiguration ausgeführt.

An den bekannten Anwendungsports war kein
BudgetFlow-Webserver aktiv.

Das Unit-Testprojekt referenziert ausschließlich
das Domain-Projekt als Anwendungsprojekt.

- Testfälle: 8
- Bestanden: 8
- Fehlgeschlagen: 0
- Übersprungen: 0
- Berichtete Testdauer: 0,8 Sekunden

Ergebnis: Bestanden.

### QT-03 – Benutzbarkeit (NFR-02)

Die Navigationswege wurden manuell ausgehend
von der Startseite überprüft.

| Ziel | Maximal | Tatsächlich | Ergebnis |
|---|---:|---:|---|
| Transaktionen | 1 | 1 | Bestanden |
| Kategorien | 1 | 1 | Bestanden |
| Finanzübersicht | 1 | 1 | Bestanden |
| Budgets | 1 | 1 | Bestanden |
| Neue Transaktion | 2 | 2 | Bestanden |

Alle fünf Navigationswege entsprechen den
spezifizierten Anforderungen.

Keine Abweichungen festgestellt.

Ergebnis: Bestanden.

### QT-04 – Datenpersistenz und Zuverlässigkeit (NFR-03)

Folgende Testdaten wurden über die Benutzeroberfläche
erfasst und erfolgreich gespeichert:

- Eigene Ausgabenkategorie: QT-Persistenz.
- Einnahme: 1.234,56 EUR, Gehalt.
- Ausgabe: 78,90 EUR, QT-Persistenz.
- Kategorie-Budget: 150,00 EUR, Dezember 2026.

Die Anwendung wurde regulär beendet und erneut gestartet.

Alle gespeicherten Testdaten und Zuordnungen
waren anschließend vollständig und unverändert verfügbar.

Der verbleibende Budgetbetrag betrug weiterhin
71,10 EUR.

Die SHA-256-Prüfsummen des logischen SQLite-Datenbestands
waren laut Vergleich vor und nach dem Neustart identisch.

Alle sechs Prüfschritte wurden erfolgreich durchgeführt.
Keine Abweichungen festgestellt.

Ergebnis: Bestanden.

### QT-05 – Lokaler Zugriffsschutz (NFR-05)

Die vorgesehene Startkonfiguration wurde anhand
von launchSettings.json, Program.cs und den
Anwendungseinstellungen überprüft.

Die tatsächlich geöffneten Netzwerkports wurden
mit lsof kontrolliert.

| Schnittstelle | Port | Ergebnis |
|---|---:|---|
| 127.0.0.1 | 7103 | Loopback |
| ::1 | 7103 | Loopback |
| 127.0.0.1 | 5092 | Loopback |
| ::1 | 5092 | Loopback |

Der lokale HTTPS-Zugriff lieferte HTTP-Status 200.

Zusätzlich wurden Zugriffsversuche über HTTP und
HTTPS von einem iPhone im selben WLAN durchgeführt.
Beide Verbindungsversuche waren erwartungsgemäß
nicht erfolgreich.

Es wurden keine Firewall- oder Netzwerkeinstellungen
für die Prüfung verändert.

Die Prüfung bezieht sich auf die vorgesehene
lokale Startkonfiguration und nicht auf die
separat bereitgestellte öffentliche Demo.

Ergebnis: Bestanden.

### QT-06 – Datenschutz (NFR-04)

**Prüfverfahren:** Statische Quellcodeanalyse,
Analyse des Netzwerkverkehrs und manueller Offline-Test.

**Statische Quellcodeanalyse:**

Die Suche nach externen URLs und Mechanismen zur
Netzwerkkommunikation ergab zwei unkritische Treffer:

- SVG-Namensraum in `_Layout.cshtml`.
- Dokumentationsverweis innerhalb eines Kommentars
  in `Program.cs`.

Es wurden keine expliziten externen Schnittstellen
oder Datenübertragungen im untersuchten
Anwendungsquellcode festgestellt.

**Analyse des Netzwerkverkehrs:**

Die sechs zentralen Anwendungsseiten wurden
mit dem Safari Web Inspector untersucht.

| Anwendungsseite | Anfragen | Externe Anfragen |
|---|---:|---:|
| Übersicht | 10 | 0 |
| Transaktionen | 9 | 0 |
| Kategorien | 8 | 0 |
| Budgets | 8 | 0 |
| Auswertungen | 8 | 0 |
| Prognose | 10 | 0 |
| Gesamt | 53 | 0 |

Alle aufgezeichneten Anfragen wurden lokal über
HTTPS auf Port 7103 verarbeitet und mit dem
HTTP-Statuscode 200 beantwortet.

Die Aufzeichnungen beziehen sich auf das Laden
der untersuchten Anwendungsseiten.

**Offline-Test:**

Bei deaktivierter Internetverbindung wurden
folgende Funktionen manuell geprüft:

| Prüfschritt | Ergebnis |
|---|---|
| Übersicht und Finanzkennzahlen | Bestanden |
| Transaktionsverwaltung | Bestanden |
| Kategorienverwaltung | Bestanden |
| Budgetverwaltung | Bestanden |
| Monatliche und jährliche Auswertungen | Bestanden |
| Interaktive Diagramme | Bestanden |
| Finanzprognose | Bestanden |

Alle sieben Prüfschritte wurden erfolgreich
durchgeführt. Es wurden keine Auffälligkeiten
gemeldet.

**Bewertung:** Unter den geprüften Bedingungen
wurden keine Übertragungen von Finanzdaten an
externe Dienste beobachtet. Die geprüften
Kernfunktionen waren ohne Internetverbindung
verfügbar.

**Ergebnis:** Bestanden.

### QT-07 – Browserkompatibilität (NFR-07)

**Prüfverfahren:** Manuelle Ausführung der neun
definierten Anwendungsfälle in drei Browsern
unter macOS.

**Browser und Versionen:**

| Browser | Version |
|---|---|
| Safari | 27.2 |
| Google Chrome | 158.0.8127.108 |
| Mozilla Firefox | 161.0.1 |

**Prüfergebnisse:**

| Anwendungsfall | Safari | Chrome | Firefox |
|---|---|---|---|
| UC-01 – Transaktion erfassen | Bestanden | Bestanden | Bestanden |
| UC-02 – Transaktion bearbeiten | Bestanden | Bestanden | Bestanden |
| UC-03 – Transaktion löschen | Bestanden | Bestanden | Bestanden |
| UC-04 – Transaktionen anzeigen und filtern | Bestanden | Bestanden | Bestanden |
| UC-05 – Kategorien verwalten | Bestanden | Bestanden | Bestanden |
| UC-06 – Finanzübersicht anzeigen | Bestanden | Bestanden | Bestanden |
| UC-07 – Budgets verwalten | Bestanden | Bestanden | Bestanden |
| UC-08 – Budgetstatus prüfen | Bestanden | Bestanden | Bestanden |
| UC-09 – Finanzprognose anzeigen | Bestanden | Bestanden | Bestanden |

**Bewertung:** Alle 27 Browserprüfungen wurden
erfolgreich durchgeführt. Es wurden keine
blockierenden Fehler festgestellt.

Die Ergebnisse beziehen sich auf die dokumentierten
Browserversionen unter macOS. Andere Betriebssysteme
und Browserversionen wurden nicht untersucht.

**Ergebnis:** Bestanden.

### QT-08 – Performance (NFR-01)

**Prüfverfahren:** Messung vollständiger HTTP-Antworten
mit curl in einer isolierten lokalen Testumgebung.

**Technische Testumgebung:**

| Komponente | Spezifikation |
|---|---|
| Hardware | Mac14,7 |
| Prozessor | Apple M2 |
| Architektur | ARM64 |
| Arbeitsspeicher | 8 GB |
| Betriebssystem | macOS 27.2.1 |
| Betriebssystem-Build | 26B131 |
| .NET SDK | 10.0.404 |
| Datenbank | SQLite |
| Ausgangsrevision | 48f5a04 |
| Build-Konfiguration | Release |
| Umgebung | Production |
| Testadresse | https://localhost:7123 |

**Testdaten:**

- 1.000 synthetische Transaktionen im Jahr 2026.
- 200 Einnahmen und 800 Ausgaben.
- Fünf verwendete Transaktionskategorien.
- 83 bis 84 Transaktionen pro Kalendermonat.
- Ein Gesamtbudget und vier Kategorie-Budgets
  für Dezember 2026.
- Erfolgreiche Prüfung der Datenbankintegrität
  und der Fremdschlüsselbeziehungen.

Die Testdaten wurden in einem separaten Git-Worktree
erzeugt. Die bestehenden Anwendungs- und Testdaten
blieben unverändert.

**Messverfahren:**

Vor der Zeitmessung wurden die Inhalte aller vier
HTTP-Antworten anhand erwarteter Finanzwerte bzw.
Transaktionskennungen überprüft.

Für jede Seite wurde anschließend eine Aufwärmanfrage
ausgeführt. Danach erfolgten zehn sequenzielle
Messungen pro Seite ohne parallele Testanfragen.

Gemessen wurde die vollständige HTTP-Antwortzeit
einschließlich des Empfangs des Antwortinhalts.
Die Darstellung im Browser ist nicht Bestandteil
dieser Messung.

Die Zertifikatsprüfung wurde ausschließlich für
den lokalen HTTPS-Test deaktiviert.

**Geprüfte Endpunkte:**

- `/Transactions`
- `/Reports?Year=2026&Month=12&ViewMode=table`
- `/Reports?Year=2026&Month=0&ViewMode=table`
- `/Budgets?MonthText=12.2026`

**Aufwärmanfragen:**

| Seite | Antwortzeit (ms) |
|---|---:|
| Transaktionen | 63,486 |
| Monatsübersicht | 24,064 |
| Jahresübersicht | 25,135 |
| Budgetübersicht | 23,074 |

**Einzelmessungen in Millisekunden:**

| Nr. | Transaktionen | Monat | Jahr | Budgets |
|---:|---:|---:|---:|---:|
| 1 | 60,984 | 28,757 | 22,647 | 20,824 |
| 2 | 65,162 | 27,335 | 22,871 | 21,049 |
| 3 | 63,239 | 23,655 | 23,125 | 22,553 |
| 4 | 66,063 | 26,351 | 23,686 | 20,770 |
| 5 | 62,052 | 20,961 | 22,182 | 21,855 |
| 6 | 67,243 | 21,213 | 22,237 | 20,512 |
| 7 | 67,776 | 23,412 | 21,624 | 20,993 |
| 8 | 63,580 | 23,959 | 21,532 | 21,268 |
| 9 | 62,054 | 20,214 | 22,526 | 21,624 |
| 10 | 62,723 | 19,511 | 23,137 | 21,275 |

**Zusammenfassung:**

| Seite | Min. (ms) | Mittelwert (ms) | Max. (ms) | Ergebnis |
|---|---:|---:|---:|---|
| Transaktionen | 60,984 | 64,088 | 67,776 | Bestanden |
| Monatsübersicht | 19,511 | 23,537 | 28,757 | Bestanden |
| Jahresübersicht | 21,532 | 22,557 | 23,686 | Bestanden |
| Budgetübersicht | 20,512 | 21,272 | 22,553 | Bestanden |

**Größe der HTTP-Antworten:**

| Seite | Größe (Byte) |
|---|---:|
| Transaktionen | 3.915.185 |
| Monatsübersicht | 18.378 |
| Jahresübersicht | 29.554 |
| Budgetübersicht | 39.619 |

Alle 40 gemessenen Anfragen wurden mit dem
HTTP-Statuscode 200 beantwortet.

**Abweichung im ersten Testdurchlauf:**

Im ursprünglichen Messdurchlauf fehlte bei der
Monats- und Jahresübersicht der Query-Parameter
`ViewMode`.

Dadurch lieferte die Anwendung eine Validierungsmeldung
anstelle der erwarteten Finanzübersicht.

Die ursprüngliche Messreihe wurde deshalb verworfen.
Nach Ergänzung des Parameters `ViewMode=table` und
erfolgreicher Inhaltsprüfung wurden alle 40 Messungen
erneut durchgeführt.

Die Behandlung eines fehlenden ViewMode-Parameters
wurde in Issue #50 aufgenommen und am 09.12.2026
korrigiert. Die Nachprüfung ist nachfolgend dokumentiert.

**Bewertung:**

Alle 40 gültigen Messungen unterschritten die
vorgegebene Grenze von 2.000 Millisekunden.

Die längste gemessene Antwortzeit betrug
67,776 Millisekunden und lag damit rund 96,61 %
unterhalb der Anforderungsgrenze.

Die Ergebnisse gelten für die dokumentierte lokale
Einzelnutzerumgebung mit 1.000 Transaktionen.
Eine Aussage zur Performance bei parallelem Zugriff
oder größeren Datenbeständen wird daraus nicht
abgeleitet.

**Ergebnis:** Bestanden.

#### Nachprüfung am 09.12.2026 (Issue #50)

**Korrektur der Robustheit:**

Der Parameter `ViewMode` wurde im PageModel der
Auswertungsseite als nullable deklariert.
Fehlende, leere oder nicht unterstützte Werte
werden auf die Tabellenansicht zurückgeführt.

Die Finanzberechnung und das Datenbankmodell
blieben unverändert.

**HTTP-basierte Robustheitsprüfung:**

| ID | Prüfszenario | Ergebnis |
|---|---|---|
| RT-01 | Monatsübersicht ohne ViewMode | Bestanden |
| RT-02 | Jahresübersicht ohne ViewMode | Bestanden |
| RT-03 | Explizite monatliche Tabellenansicht | Bestanden |
| RT-04 | Explizite jährliche Tabellenansicht | Bestanden |
| RT-05 | Explizite monatliche Diagrammansicht | Bestanden |
| RT-06 | Explizite jährliche Diagrammansicht | Bestanden |
| RT-07 | Ungültiger ViewMode | Bestanden |
| RT-08 | Leerer ViewMode | Bestanden |
| RT-09 | Ungültiger Monat | Bestanden |
| RT-10 | Ungültiges Jahr | Bestanden |
| RT-11 | Standardaufruf der Auswertungsseite | Bestanden |

Alle elf HTTP-Prüfungen waren erfolgreich.
Die erwarteten Finanzwerte blieben unverändert.
Ungültige Jahres- und Monatswerte wurden weiterhin
mit den vorgesehenen deutschen Meldungen behandelt.

**Abweichung der Testumgebung:**

Bei der visuellen Nachprüfung wurde festgestellt,
dass die Anwendung im unveröffentlichten
Production-Betrieb nicht vollständig korrekt
dargestellt wurde.

Das generierte Scoped-CSS lieferte HTTP 500.
Die Serverprotokolle bestätigten fehlende statische
Webressourcen beim Betrieb ohne veröffentlichten Build.

Die Testumgebung wurde deshalb auf eine mit
`dotnet publish` erzeugte Release-Version umgestellt.
Hierfür waren keine Änderungen an den Stylesheets
oder der Anwendungskonfiguration erforderlich.

**Veröffentlichte Testumgebung:**

| Komponente | Spezifikation |
|---|---|
| Ausgangsrevision | 48f5a04 mit Korrektur aus Issue #50 |
| Build-Konfiguration | Release |
| Bereitstellung | Frameworkabhängiger veröffentlichter Build |
| Umgebung | Production |
| Testadresse | https://localhost:7123 |
| Transaktionen | 1.000 |
| Budgets | 5 |
| Datenbankintegrität der Kopie | OK |

Die bestehende Performance-Datenbank wurde mittels
SQLite-Backup-API in die veröffentlichte
Testumgebung kopiert.

Alle acht überprüften CSS- und JavaScript-Ressourcen
wurden anschließend mit HTTP 200, passendem
Content-Type und nicht leerem Inhalt ausgeliefert.

Die visuelle Prüfung in Safari bestätigte die
korrekte Darstellung der Monats- und Jahresübersicht.
Auch die Diagrammansicht, Tooltips und Navigation
wurden erfolgreich überprüft.

**Erneute Performance-Messung:**

Die vier bisherigen Endpunkte wurden mit jeweils
einer Aufwärmanfrage und zehn sequenziellen
Messungen erneut geprüft.

**Aufwärmanfragen:**

| Seite | Antwortzeit (ms) |
|---|---:|
| Transaktionen | 215,105 |
| Monatsübersicht | 28,040 |
| Jahresübersicht | 26,898 |
| Budgetübersicht | 52,635 |

**Einzelmessungen in Millisekunden:**

| Nr. | Transaktionen | Monat | Jahr | Budgets |
|---:|---:|---:|---:|---:|
| 1 | 69,288 | 29,749 | 23,009 | 23,529 |
| 2 | 67,075 | 23,921 | 22,466 | 22,563 |
| 3 | 70,690 | 20,647 | 22,308 | 21,054 |
| 4 | 79,425 | 19,873 | 22,091 | 21,653 |
| 5 | 65,481 | 19,465 | 22,009 | 21,398 |
| 6 | 66,175 | 20,101 | 21,493 | 20,458 |
| 7 | 63,285 | 19,731 | 22,564 | 20,487 |
| 8 | 65,517 | 19,848 | 22,817 | 22,834 |
| 9 | 95,402 | 20,780 | 22,654 | 21,169 |
| 10 | 64,987 | 19,378 | 22,876 | 21,159 |

**Zusammenfassung:**

| Seite | Min. (ms) | Mittelwert (ms) | Max. (ms) | Ergebnis |
|---|---:|---:|---:|---|
| Transaktionen | 63,285 | 70,733 | 95,402 | Bestanden |
| Monatsübersicht | 19,378 | 21,349 | 29,749 | Bestanden |
| Jahresübersicht | 21,493 | 22,429 | 23,009 | Bestanden |
| Budgetübersicht | 20,458 | 21,630 | 23,529 | Bestanden |

**Größe der HTTP-Antworten:**

| Seite | Größe (Byte) |
|---|---:|
| Transaktionen | 3.919.886 |
| Monatsübersicht | 23.079 |
| Jahresübersicht | 34.255 |
| Budgetübersicht | 44.320 |

Alle 40 Anfragen lieferten HTTP 200 und einen
nicht leeren Antwortinhalt.

Die maximale Antwortzeit von 95,402 Millisekunden
lag rund 95,23 % unterhalb der Anforderungsgrenze
von 2.000 Millisekunden.

Die Messung erfasst vollständige HTTP-Antworten,
nicht die Ladezeit aller Ressourcen oder die
Darstellungszeit im Browser.

Die Ergebnisse des veröffentlichten Builds dienen
als maßgeblicher Performance-Nachweis.
Die frühere Messreihe bleibt zur Nachvollziehbarkeit
des Prüfverlaufs erhalten.

**Ergänzende Prüfungen:**

- Erfolgreicher Release-Build.
- 78 von 78 automatisierten Regressionstests bestanden.
- Keine fehlgeschlagenen oder übersprungenen Tests.
- Erneute Prüfung der Browser-Druckansicht der
  monatlichen Auswertung.
- Keine übergroßen oder fehlerhaft dargestellten
  Symbole im erneut erzeugten PDF.
- Alle relevanten Finanzinformationen auf der ersten
  Seite; lediglich die Fußzeile auf der zweiten Seite.

Eine eigenständige Druckoptimierung ist nicht
Bestandteil der spezifizierten Anforderungen.

**Abschließendes Ergebnis:** Bestanden.
NFR-01 ist auch im veröffentlichten lokalen
Production-Betrieb erfüllt.

## 5. Gesamtbewertung

| Kennzahl | Anzahl |
|---|---:|
| Qualitätsanforderungen | 8 |
| Bestanden | 8 |
| Fehlgeschlagen | 0 |
| Blockiert | 0 |
| Offen | 0 |

Alle acht definierten Qualitätsanforderungen wurden
unter den dokumentierten Prüfbedingungen erfüllt.

Sowohl die sechs verbindlichen Must-Anforderungen
als auch die beiden Should-Anforderungen wurden
erfolgreich geprüft.

Die Ergebnisse bestätigen die Erfüllung der
festgelegten Qualitätsziele im vorgesehenen
Anwendungskontext.

Festgestellte Verbesserungspunkte werden vor der
finalen Freigabe gesondert bewertet.
