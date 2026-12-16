# Was würde ein fehlerhafter Entwurf verändern?

**BudgetFlow · v1.0-rc2 · 16.12.2026**

Zwei fachliche Entscheidungen lassen sich mit einem kleinen Versuch nachvollziehen. Codex hat dazu zwei Stellen in einer separaten Wegwerfkopie geändert und je einen vorhandenen Test aufgerufen. Beide Tests bestehen im [unveränderten Kandidaten](nachweise/Testergebnisse_RC2.tsv). Die Versuche ergänzen die [persönlichen Entscheidungen](../eigenleistung.md) um eine nachträgliche technische Prüfung.

## 1. Welche Buchungen gehören auf die Karte?

Für [EV-10](../evolution/dashboard-v9.md) ist die Reihenfolge der Eingabe entscheidend. Für die Monatsauswertung zählt das Buchungsdatum. Der [Seitenhandler](../../src/BudgetFlow.Web/Pages/Index.cshtml.cs) ruft die Werte getrennt ab. Über den [TransactionService](../../src/BudgetFlow.Application/TransactionService.cs) gelangt die Abfrage bis zu `ListRecentlyAddedAsync` im [Repository](../../src/BudgetFlow.Infrastructure/TransactionRepository.cs).

| ID im Test | Datum nach der letzten Bearbeitung | Handlung |
|---|---|---|
| 1 | 02.12.2026 | Zuerst erfasst, nach der vierten Eingabe bearbeitet |
| 2 | 01.12.2026 | Zweite Eingabe |
| 3 | 01.12.2026 | Dritte Eingabe |
| 4 | 01.11.2026 | Als Letztes nachgetragen |

Das Repository sortiert für die Karte nach absteigender ID und begrenzt das Ergebnis auf drei Zeilen. Bei regulären Einfügungen in diese SQLite-Datenbank ist die ID eine Näherung für die Reihenfolge. Eine Änderung der ersten Buchung lässt ihre ID unverändert. Die normale Liste sortiert zuerst nach Datum und bei Gleichstand nach ID.

**Gegenprobe.** In der Kopie erhielt die Karte dieselbe Sortierung wie die Liste. Der [Integrationstest](../../tests/BudgetFlow.IntegrationTests/TransactionServiceTests.cs) erwartete die IDs **4, 3, 2** und erhielt **1, 3, 2**. Die neu erfasste Novemberbuchung verschwand von der Karte. Genau diese Abweichung löste den Fehler im Vergleich aus.

Wäre künftig „zuletzt bearbeitet“ gefordert, müsste die Anwendung Anlegen und Ändern zeitlich erfassen. Eine mögliche Lösung wäre ein UTC-Zeitstempel pro Schreibvorgang mit der ID als zweitem Sortierschlüssel. Für Altdaten fehlt die frühere Bearbeitungszeit. Eine Migration müsste diesen unbekannten Wert kenntlich machen und eine Ersatzreihenfolge festlegen. Diese Variante ist ein Entwurf für eine andere Anforderung.

## 2. Wann überschreiten Kategorien zusammen das Gesamtbudget?

Bei 5.000 € Einnahmen, 3.500 € Gesamtlimit und zweimal 2.000 € Kategorienlimit liegt jede Kategorie für sich unter dem Gesamtlimit. Zusammen übersteigen die geplanten Grenzen es um 500 €. Das [Berechnungsmodell](../../src/BudgetFlow.Application/BudgetPlanningWarnings.cs) vergleicht die Summe der Kategoriegrenzen mit dem Gesamtlimit. Die Ausgaben spielen in dieser Rechnung keine Rolle.

**Gegenprobe.** In der Kopie verwendete die Berechnung die größte einzelne Grenze. Der [Unit-Test](../../tests/BudgetFlow.UnitTests/BudgetPlanningWarningTests.cs) erwartete **500 €** und erhielt **0 €**. Das zeigt, warum ein Test mit nur einer Kategorie diesen Fehler übersehen würde. Die gesonderte [Integrationsprüfung](../../tests/BudgetFlow.IntegrationTests/BudgetServiceTests.cs) prüft mit gespeicherten Werten zusätzlich den Unterschied zwischen Planungslücke, tatsächlichem Saldo und Restbudget.

## Reproduktion in einer gesonderten Testkopie

Die folgenden Befehle im Projektordner zunächst auf dem unveränderten Stand ausführen. Für die Gegenproben in einer separaten Kopie die angegebenen Ausdrücke ersetzen und die Befehle mit erneutem Build wiederholen.

| Ort | Ausgangsausdruck | Variante im Versuch |
|---|---|---|
| `TransactionRepository.ListRecentlyAddedAsync` | `.OrderByDescending(t => t.Id)` | `.OrderByDescending(t => t.Date).ThenByDescending(t => t.Id)` |
| `BudgetPlanningWarnings.Calculate` | `.Sum(b => b.Limit)` | `.Select(b => b.Limit).DefaultIfEmpty(0m).Max()` |

```bash
dotnet test tests/BudgetFlow.IntegrationTests -c Release --filter "FullyQualifiedName~RecentForDashboard_ReturnsLastThreeInsertionsAcrossMonths"
dotnet test tests/BudgetFlow.UnitTests -c Release --filter "FullyQualifiedName~SumOfCategoryLimitsIsComparedNotOnlyIndividualLimits"
```

Der jeweilige Vergleich scheiterte in der geänderten Kopie genau einmal. Das Ergebnis gilt für diese zwei gezielten Varianten. Es ist keine Aussage darüber möglich, wie viele andere Fehler die Tests erkennen würden.
