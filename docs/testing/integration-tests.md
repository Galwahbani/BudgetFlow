# Integrationstests – BudgetFlow

> Historischer Prüfbericht zum jeweils angegebenen Stand. Aktuelle lokale Regression vom 15.12.2026: [Evolutions- und Prüfbericht](../evolution/beta-2026-12-15.md). Die damaligen Messreihen werden nicht als neu ausgeführt dargestellt.

## 1. Ziel

Die Integrationstests überprüfen das Zusammenspiel
der Anwendungsservices, Repositories, Entity
Framework Core und der SQLite-Datenbank.

## 2. Teststrategie

Die Tests verwenden eine reale SQLite-Datenbank
anstelle eines simulierten Datenbankproviders.

Für jeden Test wird eine separate temporäre
Datenbank erstellt. Die Initialisierung erfolgt
durch die produktiven EF-Core-Migrationen.

Die referenzielle Integrität ist aktiviert.
Nach Abschluss des Tests wird die temporäre
Datenbank automatisch entfernt.

Persönliche Finanzdaten werden nicht verwendet.

## 3. Testumfang und Anforderungsbezug

| Testklasse | Testgegenstand | Anforderungsbezug | Testfälle |
|---|---|---|---:|
| DatabaseTests | Migrationen, Persistenz, Eindeutigkeit und referenzielle Integrität | REQ-05, REQ-07, REQ-14, REQ-15, BR-03 | 6 |
| DatabaseConstraintTests | Datenbankseitige Validierung von Geldbeträgen | BR-01 | 2 |
| ReportingServiceTests | Monatsübersicht, Jahresübersicht und Finanzprognose | REQ-06, REQ-10, REQ-13, REQ-16 | 3 |
| TransactionServiceTests | Erstellung, Änderung, Löschung, Filterung und Kategorietypprüfung | REQ-01 bis REQ-04, REQ-09, REQ-15, BR-02 | 5 |
| CategoryServiceTests | Kategorienverwaltung und Löschschutz | REQ-05, BR-03 | 5 |
| BudgetServiceTests | Budgetverwaltung und Budgetstatus | REQ-07, REQ-08, REQ-14, BR-05, BR-06 | 4 |
| Gesamt | | | 25 |

Die Zuordnung beschreibt den fachlichen Bezug.
Die vollständige Überprüfung der Akzeptanzkriterien
erfolgt zusätzlich durch Akzeptanztests.

## 4. Durchführung

Testprojekt:

    tests/BudgetFlow.IntegrationTests/

Integrationstests separat ausführen:

    dotnet test tests/BudgetFlow.IntegrationTests/BudgetFlow.IntegrationTests.csproj

Gesamte Testsuite ausführen:

    dotnet test BudgetFlow.slnx

Testumgebung:

- macOS
- .NET 10.0.15
- Entity Framework Core SQLite 10.0.15
- xUnit.net VSTest Adapter 3.1.4

### Erweiterung während der Akzeptanzprüfung

Der Integrationstest
`CreateAsync_CategoryTypeMismatch_IsRejected`
überprüft beide ungültigen Kombinationen:

- Einnahme mit Ausgabenkategorie (AC-01-03).
- Ausgabe mit Einnahmenkategorie (AC-02-03).

Beide Testfälle bestätigen, dass keine ungültige
Transaktion gespeichert wird.

## 5. Testergebnisse

Stand: Abschließender Regressionstest der
funktionalen Akzeptanzprüfung, Commit `6948c9d`.

| Kennzahl | Ergebnis |
|---|---:|
| Integrationstests | 25 |
| Erfolgreiche Integrationstests | 25 |
| Unit-Tests | 53 |
| Erfolgreiche Unit-Tests | 53 |
| Gesamte Testfälle | 78 |
| Fehlgeschlagene Testfälle | 0 |
| Übersprungene Testfälle | 0 |
| Erfolgsquote | 100 % |
| Berichtete Gesamttestdauer | 1,6 Sekunden |

Alle ausgeführten automatisierten Tests waren
erfolgreich.

Die vollständige Solution mit sechs Projekten
wurde ebenfalls erfolgreich kompiliert.

## 6. Bewertung und Abgrenzung

Die getesteten Anwendungsservices und
Datenbankoperationen liefern die erwarteten
Ergebnisse.

Die Datenbankmigrationen, die Persistenz und
die geprüften Integritätsbedingungen
funktionieren wie vorgesehen.

Die Erfolgsquote entspricht keiner vollständigen
Quellcode- oder Anforderungsabdeckung.

Die funktionale Überprüfung der Benutzeroberfläche
ist in den [Akzeptanztests](acceptance-tests.md)
dokumentiert.

Die abschließende Prüfung der Qualitätsanforderungen
erfolgt separat.

## 7. Nachvollziehbarkeit

Zugehöriges GitHub Issue: #41.

Die Testimplementierung und Testergebnisse
werden über Git und GitHub versioniert.
