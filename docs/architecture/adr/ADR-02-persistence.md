# ADR-02 – SQLite und Entity Framework Core

## Status

Akzeptiert.

## Kontext

BudgetFlow muss Transaktionen, Kategorien und
Budgets dauerhaft und konsistent speichern.

Eine externe Datenbankinfrastruktur soll
für den lokalen Betrieb nicht erforderlich sein.

## Anforderungsbezug

- REQ-01 bis REQ-05
- REQ-07
- REQ-14
- NFR-01: Performance
- NFR-03: Datenpersistenz
- NFR-04: Datenschutz
- CON-03: SQLite

## Betrachtete Alternativen

1. JSON-Dateien:
   Einfache Speicherung, jedoch zusätzlicher
   Aufwand für Abfragen, Beziehungen und Integrität.

2. SQLite mit Entity Framework Core:
   Relationale Datenhaltung in einer lokalen
   Datenbankdatei mit objektbezogenem Datenzugriff.

3. PostgreSQL oder SQL Server:
   Leistungsfähige Datenbanksysteme, jedoch
   zusätzlicher Installations- und Betriebsaufwand.

## Entscheidung und Begründung

SQLite wird als relationale Datenbank eingesetzt.

Entity Framework Core übernimmt die Abbildung
zwischen Fachobjekten und relationalem Datenmodell
sowie die Verwaltung der Datenbankmigrationen.

Der Datenzugriff erfolgt innerhalb der
Infrastrukturschicht.

SQLite benötigt keinen separaten Datenbankserver
und entspricht damit dem lokalen Betriebsmodell.

Geldbeträge werden für die Datenpersistenz
als ganzzahlige Centbeträge vorgesehen,
um Rundungsprobleme durch binäre
Gleitkommazahlen zu vermeiden.

Das genaue Datenbankschema und die zulässigen
Wertebereiche werden im Detailentwurf festgelegt.

## Konsequenzen

Positiv:

- Keine externe Datenbankinfrastruktur.
- Lokale und dauerhafte Datenhaltung.
- Unterstützung relationaler Integritätsbedingungen.
- Nachvollziehbare Änderungen des Datenbankschemas.

Negativ:

- Abhängigkeit von EF Core und dem SQLite-Provider.
- Provider-spezifische Einschränkungen.
- Zusätzlicher Aufwand für Migrationen.
- Die lokale Datenbankdatei muss vor Verlust
  und unberechtigtem Zugriff geschützt werden.

## Geplante Überprüfung

- Integrationstests mit einer SQLite-Testdatenbank.
- Prüfung referenzieller Integrität.
- Prüfung der Eindeutigkeitsbedingungen.
- Persistenzprüfung nach einem Neustart.
- Prüfung exakter Geldbeträge und Berechnungen.
- Performancemessung gemäß NFR-01.
