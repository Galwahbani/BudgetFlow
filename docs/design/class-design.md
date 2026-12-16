# Klassenentwurf – BudgetFlow

> Dieses Dokument beschreibt die ursprüngliche akademische Basis bzw. den damaligen Entwurfsstand. Ergänzungen und die Abgrenzung des optionalen Online-Betabetriebs siehe [Evolutionsbericht (15.12.2026)](../evolution/beta-2026-12-15.md). Historische Anforderungen und Nachweise bleiben erhalten.

## 1. Klassendiagramm

![UML-Klassendiagramm](class-diagram.svg)

[PlantUML-Quelle](class-diagram.puml)

Das Klassendiagramm zeigt die zentralen Fachklassen,
Anwendungsservices und Repository-Schnittstellen.
Frameworkklassen und DTOs werden nicht vollständig dargestellt.

Der historische Entwurf zeigt für `ForecastCalculator.Calculate`
den Erfolgsfall mit `ForecastResult`. Die Implementierung gibt
`ForecastResult?` zurück. Fehlt in einem der drei abgeschlossenen
Vormonate jede Buchung, liefert die Methode `null`. Ein Monat
mit gleich hohen Einnahmen und Ausgaben zählt dagegen als erfasst.
[Berechnung](../../src/BudgetFlow.Domain/ForecastCalculator.cs) · [Grenzfälle](../../tests/BudgetFlow.UnitTests/ForecastCalculatorTests.cs)

## 2. Verantwortlichkeiten

| Klasse | Verantwortung | Anforderungen |
|---|---|---|
| Transaction | Einnahmen und Ausgaben | REQ-01, REQ-02, REQ-03, REQ-04, REQ-15 |
| Category | Verwaltung der Kategorien | REQ-05 |
| Budget | Monatliche Budgetgrenzen | REQ-07, REQ-14 |
| Money | Validierung und Umrechnung von Geldbeträgen | BR-01 |
| FinancialCalculator | Finanz- und Budgetberechnungen | REQ-06, REQ-08, REQ-10, REQ-13 |
| ForecastCalculator | Berechnung historischer Durchschnittswerte und prognostizierter Salden | REQ-16 |

## 3. Fachliche Entscheidungen

- Jede Transaktion gehört zu genau einer Kategorie.
- Der Transaktionstyp wird aus dem Kategorietyp abgeleitet.
- Der Typ einer Kategorie ist unveränderlich.
- Bei der Bearbeitung einer Transaktion bleibt ihr Typ erhalten.
- Geldbeträge werden als ganzzahlige Centbeträge gespeichert.
- Die Eingabe und Ausgabe von Geldbeträgen erfolgt als decimal.
- Ungültige Beträge werden nicht durch Rundung akzeptiert.
- Kategorienamen werden für die Eindeutigkeitsprüfung
  normalisiert.
- Eine verwendete oder vordefinierte Kategorie darf
  nicht gelöscht werden.
- Ein Budget ohne Kategorie stellt das Gesamtbudget dar.
- Kategorie-Budgets verwenden ausschließlich Ausgabenkategorien.
- Month bezeichnet den ersten Tag eines Kalendermonats.
- Gesamtbudgets und Kategorie-Budgets werden unabhängig
  voneinander ausgewertet.
- Der Zustand der Fachobjekte wird über kontrollierte
  Methoden geändert. Schreibzugriffe von außen werden
  durch private Setter verhindert.

## 4. Anwendungsschicht

| Service | Use Cases | Anforderungen |
|---|---|---|
| TransactionService | UC-01, UC-02, UC-03, UC-04 | REQ-01, REQ-02, REQ-03, REQ-04, REQ-09, REQ-15 |
| CategoryService | UC-05 | REQ-05 |
| OverviewService | UC-06 | REQ-06, REQ-10, REQ-13 |
| ForecastService | UC-09 | REQ-16 |
| BudgetService | UC-07, UC-08 | REQ-07, REQ-08, REQ-14 |

Die Services koordinieren die Anwendungsfälle.
Eingabemodelle und DTOs bilden die Schnittstelle
zur Präsentationsschicht. Geldbeträge werden dort
als decimal und Transaktionstypen als validierte
Werte übertragen.

Die Repository-Schnittstellen stellen die notwendigen
Lese-, Schreib- und Prüfoperationen bereit.

Ihre Implementierungen TransactionRepository,
CategoryRepository und BudgetRepository befinden sich
in BudgetFlow.Infrastructure und verwenden
BudgetFlowDbContext.

Die Razor PageModels verwenden die Anwendungsservices
und greifen nicht direkt auf die Datenbank zu.

Der ForecastService ermittelt die Transaktionen der letzten
drei abgeschlossenen Kalendermonate über das bestehende
ITransactionRepository.

Der ForecastCalculator übernimmt die fachliche Berechnung
unter Wiederverwendung des FinancialCalculator.

ForecastResult und ForecastMonth enthalten die fachlichen
Ergebnisse. ForecastDto und ForecastMonthDto übertragen
diese Ergebnisse an die Präsentationsschicht.

Die Prognose verändert keine gespeicherten Finanzdaten.

## 5. Geschäftsregeln

| Regel | Umsetzung |
|---|---|
| BR-01 | Money und fachliche Validierung |
| BR-02 | Prüfung der Kategoriezuordnung |
| BR-03 | Normalisierung und Eindeutigkeit der Kategorienamen |
| BR-04 | FinancialCalculator: Einnahmen minus Ausgaben |
| BR-05 | FinancialCalculator: Budgetgrenze minus Ausgaben |
| BR-06 | Getrennte Auswertung beider Budgetarten |
| BR-07 | Kalenderbezogene Abfragen mit DateOnly |
| BR-08 | Auswertungen auf Grundlage aktueller Daten |
| BR-09 | ForecastCalculator: historische Durchschnittswerte und kumulierte Prognosesalden |

## 6. Entwurfsprinzipien

### Hohe Kohäsion

Jeder Anwendungsservice besitzt einen klar abgegrenzten
fachlichen Verantwortungsbereich.

### Lose Kopplung

Die Services verwenden Repository-Schnittstellen
anstelle konkreter Datenbankimplementierungen.
Die Abhängigkeiten werden per Dependency Injection
bereitgestellt.

### Information Hiding

Fachobjekte schützen ihren Zustand durch private Setter
und kontrollierte Änderungsmethoden.
Details der Persistenz bleiben in der Infrastruktur.

### Separation of Concerns

Darstellung, Anwendungslogik, Fachlogik und Datenzugriff
sind entsprechend ADR-01 und ADR-04 getrennt.

### DRY

Geldbetragsvalidierung und Finanzberechnungen werden
zentral implementiert und nicht in mehreren Services
oder Razor Pages wiederholt.

Diese Maßnahmen unterstützen insbesondere NFR-03,
NFR-06 und NFR-08. Der Nachweis erfolgt durch die
spätere Implementierung und die Tests.

## 7. Methodische Grundlage

Kursbuch, Kapitel 4: Software Design,
insbesondere 4.1 Design Principles und 4.2 Class Diagrams.

- [Funktionale Anforderungen](../requirements/functional-requirements.md)
- [Softwarearchitektur](../architecture/architecture.md)
- [Architekturentscheidungen](../architecture/adr/README.md)
