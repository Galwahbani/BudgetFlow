# Unit-Tests – BudgetFlow

> Historischer Prüfbericht zum jeweils angegebenen Stand. Aktuelle lokale Regression vom 15.12.2026: [Evolutions- und Prüfbericht](../evolution/beta-2026-12-15.md). Die damaligen Messreihen werden nicht als neu ausgeführt dargestellt.

## 1. Ziel

Die Unit-Tests überprüfen die fachlichen Regeln und
Finanzberechnungen unabhängig von Benutzeroberfläche
und Datenbank.

Die Durchführung erfolgt mit xUnit entsprechend
den Qualitätsanforderungen NFR-06 und NFR-08
sowie der Randbedingung CON-07.

## 2. Teststrategie

Die Tests verwenden kontrollierte, fiktive Testdaten
und fest definierte Datumswerte.

Die Testmethoden orientieren sich am
Arrange-Act-Assert-Prinzip.

Berücksichtigt werden:

- Äquivalenzklassenbildung
- Grenzwertanalyse
- Positive und negative Testszenarien
- Prüfung ungültiger Eingaben
- Prüfung unveränderter Objektzustände bei Fehlern

## 3. Testumfang und Anforderungsbezug

| Testklasse | Testgegenstand | Anforderungsbezug | Testfälle |
|---|---|---|---:|
| MoneyTests | Geldbeträge, Umrechnung und Validierung | BR-01 | 10 |
| TransactionTests | Erstellung und Änderung von Transaktionen | REQ-01 bis REQ-03, BR-01 | 8 |
| CategoryTests | Namensvalidierung und Schutz vordefinierter Kategorien | REQ-05, BR-03 | 7 |
| BudgetTests | Budgetgrenzen und Kategoriezuordnung | REQ-07, REQ-14, BR-01 | 8 |
| FinancialCalculatorTests | Summen, Salden und Budgetstatus | REQ-06, REQ-08, REQ-13, BR-04 bis BR-07 | 8 |
| ForecastCalculatorTests | Durchschnittswerte, Rundung und Prognosezeiträume | REQ-16, BR-09 | 12 |
| Gesamt | | | 53 |

Die Zuordnung beschreibt den fachlichen Bezug.
Sie stellt keine vollständige Abdeckung aller
Akzeptanzkriterien dar.

## 4. Durchführung

Testprojekt:

    tests/BudgetFlow.UnitTests/

Ausführung aus dem Projektstammverzeichnis:

    dotnet test BudgetFlow.slnx

Testumgebung:

- macOS
- .NET 10.0.15
- xUnit.net VSTest Adapter 3.1.4

## 5. Testergebnis

| Kennzahl | Ergebnis |
|---|---:|
| Ausgeführte Testfälle | 53 |
| Erfolgreiche Testfälle | 53 |
| Fehlgeschlagene Testfälle | 0 |
| Übersprungene Testfälle | 0 |
| Erfolgsquote | 100 % |
| Berichtete Testdauer | 0,8 Sekunden |

Alle ausgeführten Unit-Tests waren erfolgreich.

## 6. Bewertung und Abgrenzung

Die getesteten fachlichen Berechnungen und
Validierungsregeln liefern die erwarteten Ergebnisse.

Die Erfolgsquote entspricht nicht einer vollständigen
Quellcode- oder Anforderungsabdeckung.

Datenbankabhängige Geschäftsregeln, Anwendungsservices,
Persistenz und Benutzeroberfläche werden durch
Integrationstests und Akzeptanztests gesondert geprüft.

## 7. Nachvollziehbarkeit

Die Testimplementierung und ihre Änderungen werden
über Git und GitHub versioniert.

Zugehöriges GitHub Issue: #39.
