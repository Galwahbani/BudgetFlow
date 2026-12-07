# Prüfung der Qualitätsanforderungen – BudgetFlow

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
wird als Verbesserungspunkt für die Robustheit
der Anwendung festgehalten.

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
