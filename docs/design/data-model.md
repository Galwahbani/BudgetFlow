# Datenmodell – BudgetFlow

> Dieses Dokument beschreibt die ursprüngliche akademische Basis bzw. den damaligen Entwurfsstand. Ergänzungen und die Abgrenzung des optionalen Online-Betabetriebs siehe [Evolutionsbericht (15.12.2026)](../evolution/beta-2026-12-15.md). Historische Anforderungen und Nachweise bleiben erhalten.

## 1. Entity-Relationship-Diagramm

![Datenmodell](data-model.svg)

[PlantUML-Quelle](data-model.puml) |
[SQL-Referenzschema](schema.sql)

BudgetFlow verwendet gemäß ADR-02 eine lokale
relationale SQLite-Datenbank mit drei Tabellen.

## 2. Tabellen

| Tabelle | Zweck | Anforderungen |
|---|---|---|
| Categories | Vordefinierte und eigene Kategorien | REQ-05 |
| Transactions | Einnahmen und Ausgaben | REQ-01 bis REQ-04, REQ-09, REQ-15 |
| Budgets | Monatliche Budgetgrenzen | REQ-07, REQ-08, REQ-14 |

Die Monats- und Jahresauswertungen gemäß REQ-06,
REQ-10 und REQ-13 werden aus den vorhandenen
Transaktionen berechnet.

## 3. Datenrepräsentation

- Geldbeträge: ganzzahlige Centbeträge (INTEGER).
- Datum: ISO-Format YYYY-MM-DD (TEXT).
- Budgetmonat: erster Tag des Kalendermonats.
- Transaktionstyp: 0 = Income, 1 = Expense.
- IsPredefined: 0 = false, 1 = true.
- NameKey: normalisierter Kategoriename.
- CategoryId = NULL bei Gesamtbudgets.

Der Transaktionstyp wird aus der zugehörigen
Kategorie abgeleitet und nicht redundant gespeichert.

## 4. Datenintegrität

### Datenbankbedingungen

- Jede Tabelle besitzt einen Primärschlüssel.
- Transaktionen benötigen eine vorhandene Kategorie.
- Geldbeträge und Budgetgrenzen müssen positiv sein.
- Kategorienamen sind je Transaktionstyp eindeutig.
- Referenzierte Kategorien dürfen nicht gelöscht werden.
- Pro Monat ist höchstens ein Gesamtbudget zulässig.
- Pro Kategorie und Monat ist höchstens ein
  Kategorie-Budget zulässig.

Die Fremdschlüsselprüfung muss für jede
Datenbankverbindung aktiviert sein.

### Fachliche Validierung

Die Anwendung prüft zusätzlich:

- Gültige Geldbeträge mit höchstens zwei Nachkommastellen.
- Gültige Datumswerte und Budgetmonate.
- Übereinstimmung von Transaktions- und Kategorietyp.
- Unveränderlichkeit des Transaktionstyps.
- Schutz vordefinierter Kategorien.
- Verwendung ausschließlich von Ausgabenkategorien
  für Kategorie-Budgets.

## 5. Umsetzung

Die Datenbank wird mit Entity Framework Core
und SQLite in BudgetFlow.Infrastructure verwaltet.

Das SQL-Schema dient als Referenz für den Entwurf.
Die tatsächliche Datenbankstruktur wird durch
EF-Core-Migrationen erstellt.

Die Persistenz unterstützt insbesondere NFR-03.
Die Einhaltung der Datenintegrität wird durch
Integrationstests überprüft.

## 6. Referenzen

- [Klassenentwurf](class-design.md)
- [ADR-02 – Persistenz](../architecture/adr/ADR-02-persistence.md)
- [Funktionale Anforderungen](../requirements/functional-requirements.md)
- [SQLite Foreign Keys](https://www.sqlite.org/foreignkeys.html)
- [SQLite Partial Indexes](https://www.sqlite.org/partialindex.html)
