# Qualitätsanforderungen

> Dieses Dokument beschreibt die ursprüngliche akademische Basis bzw. den damaligen Entwurfsstand. Ergänzungen und die Abgrenzung des optionalen Online-Betabetriebs siehe [Evolutionsbericht (15.12.2026)](../evolution/beta-2026-12-15.md). Historische Anforderungen und Nachweise bleiben erhalten.

## 1. Ziel und Methodik

Die Qualitätsanforderungen beschreiben nichtfunktionale
Eigenschaften von BudgetFlow.

Die Formulierung orientiert sich an Kapitel 2.2.2
des Kursbuchs. Jede Anforderung besitzt eine eindeutige
ID, eine Begründung und ein überprüfbares Kriterium.

Die nachfolgenden Prüfverfahren sind geplant.
Die tatsächlichen Ergebnisse werden im Testbericht
dokumentiert.

## 2. Qualitätsanforderungen

### NFR-01 – Performance

- Qualitätsmerkmal: Performance
- Quelle: QS-01
- Stakeholder: SH-01
- Priorität: Should

#### Anforderung

Bei einem Datenbestand von 1.000 Transaktionen
müssen die Transaktionsliste, die Monatsübersicht,
die Jahresübersicht und die Budgetübersicht
innerhalb von jeweils zwei Sekunden eine vollständige
HTTP-Antwort liefern.

Die Messung erfolgt bei lokal gestarteter Anwendung
mit einem einzelnen Nutzer und ohne parallele Last.

#### Begründung

Kurze Antwortzeiten ermöglichen eine angenehme
und regelmäßige Nutzung der Anwendung.

#### Überprüfung

- Erzeugen eines Testdatenbestands mit 1.000 Transaktionen.
- Starten der Anwendung und einmaliger Aufruf jeder Übersicht.
- Anschließend zehn Zeitmessungen pro Übersicht.
- Messung vom Absenden der HTTP-Anfrage bis zum
  vollständigen Empfang der HTTP-Antwort.
- Erwartetes Ergebnis: Jede Messung beträgt
  höchstens zwei Sekunden.
- Dokumentation der verwendeten Testumgebung.

### NFR-02 – Benutzbarkeit

- Qualitätsmerkmal: Usability
- Quelle: QS-01
- Stakeholder: SH-01
- Priorität: Must

#### Anforderung

Die vier zentralen Funktionsbereiche
Transaktionen, Kategorien, Finanzübersicht
und Budgets müssen von der Hauptnavigation
mit jeweils einem Navigationsschritt erreichbar sein.

Das Formular zum Erfassen einer Transaktion muss
von der Startseite mit höchstens zwei
Navigationsschritten erreichbar sein.

#### Begründung

Die Kernfunktionen sollen ohne unnötige
Navigationswege erreichbar sein.

#### Überprüfung

Manuelle Prüfung der Navigationswege,
ausgehend von der Startseite.

Erwartetes Ergebnis: Die festgelegte maximale
Anzahl an Navigationsschritten wird eingehalten.

### NFR-03 – Datenpersistenz und Zuverlässigkeit

- Qualitätsmerkmal: Reliability
- Quelle: QS-01
- Stakeholder: SH-01
- Priorität: Must

#### Anforderung

Erfolgreich gespeicherte Transaktionen, Kategorien
und Budgets müssen nach einem regulären Beenden
und erneuten Starten der Anwendung vollständig
und unverändert verfügbar sein.

#### Begründung

Ein Haushaltsbuch muss langfristig gespeicherte
Finanzdaten zuverlässig erhalten.

#### Überprüfung

- Speichern von Einnahmen, Ausgaben,
  eigenen Kategorien und Budgets.
- Beenden und erneutes Starten der Anwendung.
- Vergleich aller gespeicherten Testdaten.

Erwartetes Ergebnis: Alle gespeicherten Werte
und Zuordnungen bleiben erhalten.

### NFR-04 – Datenschutz

- Qualitätsmerkmal: Security / Privacy
- Quelle: QS-01
- Stakeholder: SH-01
- Priorität: Must

#### Anforderung

BudgetFlow darf während der regulären Nutzung
keine Finanzdaten an externe Dienste übertragen.

Die Kernfunktionen müssen bei bestehender
lokaler Laufzeitumgebung auch ohne aktive
Internetverbindung nutzbar sein.

#### Begründung

Persönliche Finanzdaten sind vertraulich.
Die Anwendung soll keine externen Dienste
für die Verarbeitung dieser Daten benötigen.

#### Überprüfung

- Prüfung der Netzwerkanfragen im Browser.
- Prüfung der Anwendung auf externe Schnittstellen.
- Durchführung der zentralen Anwendungsfälle
  bei deaktivierter Internetverbindung.

Erwartetes Ergebnis: Die Kernfunktionen bleiben
nutzbar und es werden keine Finanzdaten an
externe Systeme übertragen.

### NFR-05 – Lokaler Zugriffsschutz

- Qualitätsmerkmal: Security
- Quelle: QS-01
- Stakeholder: SH-01
- Priorität: Must

#### Anforderung

Die Anwendung darf in ihrer vorgesehenen
Startkonfiguration ausschließlich über
Loopback-Netzwerkschnittstellen erreichbar sein.

Eine Bindung des Webservers an externe
Netzwerkschnittstellen ist nicht zulässig.

#### Begründung

Da BudgetFlow keine Benutzeranmeldung besitzt,
muss ein Zugriff durch andere Geräte im Netzwerk
in der vorgesehenen Konfiguration verhindert werden.

#### Überprüfung

- Prüfung der Webserver-Konfiguration.
- Prüfung der tatsächlich geöffneten Netzwerkports.
- Zugriffsversuch über localhost.
- Zugriffsversuch von einem anderen Gerät
  im selben Netzwerk.

Erwartetes Ergebnis: Der lokale Zugriff ist möglich.
Ein Zugriff von einem anderen Gerät ist nicht möglich.

### NFR-06 – Wartbarkeit

- Qualitätsmerkmal: Maintainability
- Quelle: QS-01, QS-02
- Stakeholder: SH-02, SH-03
- Priorität: Must

#### Anforderung

Die fachliche Berechnungslogik, die Benutzeroberfläche
und der Datenzugriff müssen in getrennten
Verantwortungsbereichen organisiert werden.

Die fachliche Berechnungslogik darf keine direkten
Abhängigkeiten von Benutzeroberfläche oder
konkreter Datenbanktechnologie besitzen.

#### Begründung

Getrennte Verantwortlichkeiten erleichtern
Änderungen, Fehleranalyse und automatisierte Tests.

#### Überprüfung

Statische Prüfung der Projektstruktur,
Klassenverantwortlichkeiten und Abhängigkeiten.

Erwartetes Ergebnis: Die definierten
Verantwortungsgrenzen werden eingehalten.

### NFR-07 – Browserkompatibilität

- Qualitätsmerkmal: Compatibility
- Quelle: QS-01
- Stakeholder: SH-01
- Priorität: Should

#### Anforderung

Die zentralen Anwendungsfälle müssen in den zum
Testzeitpunkt installierten stabilen Versionen
von Safari, Google Chrome und Mozilla Firefox
unter macOS ausführbar sein.

#### Begründung

Die Nutzung soll nicht von einem einzelnen
Webbrowser abhängig sein.

#### Überprüfung

Manuelle Ausführung der Use Cases UC-01 bis UC-09
mit den drei genannten Browsern.

Die verwendeten Browserversionen werden
im Testbericht dokumentiert.

Erwartetes Ergebnis: Die vorgesehenen Kernfunktionen
sind ohne funktionsverhindernde Fehler nutzbar.

### NFR-08 – Testbarkeit

- Qualitätsmerkmal: Maintainability / Testability
- Quelle: QS-02
- Stakeholder: SH-02, SH-03
- Priorität: Must

#### Anforderung

Die Berechnung von Einnahmensummen, Ausgabensummen,
Salden, Budgetrestbeträgen und Budgetüberschreitungen
muss ohne gestarteten Webserver und ohne Verbindung
zu einer produktiven Datenbank automatisiert
testbar sein.

#### Begründung

Die fachliche Kernlogik muss unabhängig von der
Benutzeroberfläche reproduzierbar überprüft werden können.

#### Überprüfung

Ausführung automatisierter Unit-Tests für
die fachlichen Berechnungen.

Erwartetes Ergebnis: Alle zugehörigen Tests
lassen sich unabhängig von Webserver und
produktiver Datenbank ausführen.

## 3. Abgrenzung

BudgetFlow ist eine lokal betriebene
Einzelnutzeranwendung.

Eine garantierte Hochverfügbarkeit,
Mehrbenutzerskalierung und eine Absicherung
für den öffentlichen Internetbetrieb werden
für v1.0 nicht gefordert.

Der lokale Zugriffsschutz ersetzt keine
Benutzerauthentifizierung und keine
Verschlüsselung gespeicherter Daten.

Der Schutz des lokalen Benutzerkontos und
des Computers liegt außerhalb des Systems.

## 4. Methodische Grundlage

Kursbuch: Software Engineering – An Introduction to
Key Activities, Processes, and Tools.

Kapitel 2.2.2: Quality Requirements.
