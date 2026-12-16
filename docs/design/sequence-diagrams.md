# Sequenzdiagramme – BudgetFlow

> [Ergänzung für V9](../current/diagrams/README.md) · [Entwicklung und Prüfungen](../evolution/evolution-overview.md)

Die Sequenzdiagramme konkretisieren zwei zentrale
Anwendungsfälle und zeigen das Zusammenspiel
der Präsentationsschicht, Anwendungslogik,
Fachlogik und Persistenz.

Die Abbildungen zeigen den Entwurf von v0.2. Die Beschriftungen
der Rückpfeile beschreiben die fachlichen Ergebnisse.

## UC-01 – Transaktion erfassen

![Sequenzdiagramm UC-01](sequence-uc01.svg)

[PlantUML-Quelle](sequence-uc01.puml)

**Anforderungen:** REQ-01, REQ-02, REQ-15.

**Geschäftsregeln:** BR-01, BR-02, BR-07, BR-08.

Der TransactionService prüft die Eingaben und
die gewählte Kategorie. Bei gültigen Eingaben
wird die Transaktion gespeichert. Bei ungültigen
Eingaben erfolgt keine Speicherung.

„Gespeicherte Transaktion“ bezeichnet im Diagramm den Abschluss
des Schreibvorgangs. Die Methode `AddAsync` gibt einen `Task` zurück.
Nach dem Speichern wandelt der Dienst das übergebene Objekt mit der
vergebenen ID in ein `TransactionDto` um.
[TransactionRepository](../../src/BudgetFlow.Infrastructure/TransactionRepository.cs) · [TransactionService](../../src/BudgetFlow.Application/TransactionService.cs)

## UC-08 – Budgetstatus anzeigen

![Sequenzdiagramm UC-08](sequence-uc08.svg)

[PlantUML-Quelle](sequence-uc08.puml)

**Anforderungen:** REQ-07, REQ-08, REQ-14.

**Geschäftsregeln:** BR-05, BR-06, BR-07, BR-08.

Der BudgetService lädt die Budgets und die
Transaktionen des ausgewählten Monats.

Der FinancialCalculator berücksichtigt ausschließlich
relevante Ausgaben und berechnet:

Restbetrag = Budgetgrenze - Ausgaben

Ein negativer Restbetrag kennzeichnet eine
Budgetüberschreitung. Gesamtbudgets und
Kategorie-Budgets werden unabhängig ausgewertet.

Sind keine Budgets vorhanden, wird ein
entsprechender Hinweis angezeigt.

## Methodische Grundlage

Kursbuch, Kapitel 2.5.5 (Scenarios)
und Kapitel 4 (Software Design).

- [Use Cases](../requirements/use-cases.md)
- [Klassenentwurf](class-design.md)
- [Softwarearchitektur](../architecture/architecture.md)
