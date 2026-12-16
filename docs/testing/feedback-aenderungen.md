# Was bedeutet „im Budget“?

**Ein Ausgabenlimit beantwortet eine andere Frage als der Monatssaldo.** Das Beispiel auf Seite 6 des Testberichts zeigt, weshalb die Übersicht beide Aussagen verständlich machen muss. Die folgenden Beträge beschreiben einen Rechenfall mit angenommenen Ausgaben.

| Frage | Rechnung | Ergebnis |
|---|---|---|
| Wie viel Spielraum lässt das Budget? | 3.500 € Limit − 3.000 € Ausgaben | **500 € Restbudget** |
| Wie hoch ist der Saldo im Monat? | 250 € Einnahmen − 3.000 € Ausgaben | **−2.750 € Saldo** |
| Wie weit übersteigt der Plan die Einnahmen? | 3.500 € Limit − 250 € Einnahmen | **3.250 € Planungslücke** |

Die dritte Zahl lässt sich bereits vor dem ersten Einkauf berechnen. Deshalb warnt BudgetFlow, wenn das Gesamtbudget über den bisher erfassten Monatseinnahmen liegt. Eine Sperre wäre zu streng, weil etwa eine Gehaltsbuchung noch fehlen oder eine Ausgabe aus Rücklagen bezahlt werden kann. Der Monatssaldo sagt für sich genommen nichts über das tatsächliche Bankguthaben aus.

## Die vier Vorschläge aus dem Bericht

| Empfehlung | Stand in V9 |
|---|---|
| 1 · Bei einem zu hohen Gesamtbudget warnen | **Umgesetzt mit erfassten Einnahmen.** Übersicht und Budgetseite zeigen die positive Differenz. Ein Ersatz durch einen historischen Mittelwert am Monatsanfang ist offen. |
| 2 · Budgetanteil am Einkommen und verfügbaren Sparbetrag ausweisen | **Offen.** Die vorhandene Saldoquote verwendet den Saldo als Zähler. Eine Budgetquote würde das Limit durch die Einnahmen teilen und müsste mit fehlenden Einnahmen umgehen. |
| 3 · Ein Startbudget aus Durchschnittseinnahmen abzüglich geplanter Sparraten vorschlagen | **Offen.** Die Nutzer legen das Limit selbst fest. Ein automatischer Vorschlag müsste die Datenbasis und schon berücksichtigte Sparbeträge offenlegen. |
| 4 · Die Bezeichnungen für die Saldoquote vereinheitlichen | **Offen.** In den englischen Sprachressourcen stehen weiterhin „Remaining share“ und „Balance ratio“. Eine positive Differenz ist noch kein bestätigter Sparbeitrag. |

## Ein zweiter Vergleich für Kategorien

Bei einem Gesamtlimit von 3.500 € und Kategoriegrenzen von zusammen 5.000 € erscheint ein weiterer Hinweis über **1.500 €**. Auch zwei einzelne Grenzen von je 2.000 € überschreiten zusammen das Gesamtbudget um 500 €. Die Anwendung prüft daher die Summe. Beide Warnungen setzen ein Gesamtbudget voraus.

Der Unit-Test `BudgetExceedsIncomeAndCategoryTotalExceedsOverall` übergibt vorbereitete Budgetwerte an die Berechnung der Hinweise. Er prüft die beiden Warnbeträge von 3.250 € und 1.500 €. Das Restbudget von 500 € steht bereits in den Testdaten. [Berechnung der Hinweise](../../src/BudgetFlow.Application/BudgetPlanningWarnings.cs) · [Unit-Tests](../../tests/BudgetFlow.UnitTests/BudgetPlanningWarningTests.cs)

Der Integrationstest `SavedLimitsAndBookings_ProduceIndependentBalanceAndPlanningWarnings` speichert die Buchungen und Budgets in SQLite. Er lädt die Daten in einem neuen Datenbankkontext und prüft beide Warnungen, das Restbudget von 500 €, den Budgetstatus und den Saldo von −2.750 €. [Integrationstest](../../tests/BudgetFlow.IntegrationTests/BudgetServiceTests.cs)

---

# Vom Befund zur Änderung

Die [Änderungsanalyse](../change-request.md) ordnet die fachlichen Anpassungen dem Stand `020cf00` und die Formularänderungen V8 (`48d29a0`) zu. V9 (`bba0227`) enthält diese Weiterentwicklung. Die Karte der zuletzt erfassten Buchungen entstand aus einer gesonderten Anforderung.

## Umsetzung und verbleibende Grenzen

| Befund im Bericht | Entscheidung und Nachweis |
|---|---|
| **Dezimaltrennzeichen** · S. 3, 6 und 11 | **Umgesetzt · EV-01/07.** [MoneyInputTests](../../tests/BudgetFlow.UnitTests/MoneyInputTests.cs) prüft unter anderem, dass `12.50` und `12,50` beide 1.250 Cent ergeben. Gruppierte Zahlen bleiben bei der Eingabe ausgeschlossen. Die Ausgabe richtet sich nach der gewählten Sprache. |
| **Extrembetrag** · S. 3 und 6 | **Obergrenze umgesetzt · EV-02.** 99.999.999.999 € wurden im damaligen Test angenommen. Heute liegt die Grenze je neuem oder bearbeitetem Einzelbetrag bei 1.000.000 €. [Grenzwerttests](../../tests/BudgetFlow.IntegrationTests/BetaAdjustmentTests.cs) prüfen auch einen Cent darüber. Summen dürfen höher sein. Eine zusätzliche Rückfrage unterhalb des Limits bleibt offen. |
| **Doppelte Kategorie** · S. 5 | **Umgesetzt · EV-03.** Beim Anlegen und Umbenennen sind die Standardnamen in allen drei Sprachen je Buchungstyp reserviert. 18 [Testfälle](../../tests/BudgetFlow.IntegrationTests/BetaAdjustmentTests.cs) prüfen englische und arabische Varianten, darunter „Groceries“. Bestehende Namenskonflikte werden nicht automatisch umbenannt. |
| **Sparziele** · S. 9–10 | **Teilweise umgesetzt · EV-05.** Die Anzeige „5.760 € von 2.700 €“ vermischte Einzahlungen und Zielabdeckung. Die [Planansicht](../../src/BudgetFlow.Web/Pages/Plan/Index.cshtml) trennt Ist-Betrag, Abdeckung und Überschuss. Bei 130 € für ein Ziel von 100 € bleiben 130 € erfasst, davon 30 € über dem Ziel. Weitere Beiträge sind möglich. Die automatische Zuteilung endet. |
| **Prognose** · S. 8–10 | **Modell beibehalten · EV-06.** Die [Berechnung](../../src/BudgetFlow.Domain/ForecastCalculator.cs) verwendet drei abgeschlossene Monate. Bei 300 €, 450 € und 600 € würde ein Mittelwert allein den Anstieg verdecken. Trend, laufender Monat und Abzug geplanter Sparraten bleiben offen. |
| **Registrierung** · S. 2–3 | **Teilweise umgesetzt · EV-09.** V8 ergänzt Feldhinweise, Liveprüfung und den Erhalt des Benutzernamens. Passwörter und Einladungscode werden bei serverseitiger Ablehnung geleert. Der Vorschlag, den Code im Formular zu behalten, wurde aus Schutzgründen nicht übernommen. |

## Ergänzungen im Abgabekandidaten v1.0-rc1

Für die arabische Diagrammachse aus dem Bericht (S. 4 und 12–13) gilt jetzt ein konkretes Kriterium. Der Monatsbeginn liegt links, das Enddatum rechts. Damit folgt die Beschriftung der zeitlichen Reihenfolge der Datenpunkte. Auch die Sparanzeige hat einen zusätzlichen Grenzfall. Bei 999,99 € für ein Ziel von 1.000 € muss der fehlende Cent sowohl am Restbetrag als auch an der Deckung unter 100 % erkennbar sein. [Abnahmeszenarien EV-05 und EV-07](../current/requirements.md)

Der Bericht regt außerdem einen gemeinsamen Planungspuffer, Hinweise auf ähnliche Buchungen und besser beschriftete Schaltflächen an. Diese Vorschläge sind offen. Die Prognose rundet die durchschnittlichen Einnahmen und Ausgaben jeweils auf Cent und schreibt den daraus berechneten Monatssaldo fort. Bei 2.350 € Einnahmen in drei Monaten ohne Ausgaben beträgt der gerundete Monatswert 783,33 €. Sechsmal 783,33 € ergeben 4.699,98 € und damit zwei Cent weniger als die Rechnung mit dem ungerundeten Mittelwert. [Tests zur Rundungsregel](../../tests/BudgetFlow.UnitTests/ForecastCalculatorTests.cs)

Die Einordnung bis V9 beruht auf dem [damaligen Prüflauf](documentation-v9.md) und der externen Beobachtung. Die [Nachweismatrix](../traceability.md) ordnet die zusätzlichen Prüffälle dem Abgabekandidaten zu. Eine erneute Abnahme durch die Testperson ist nicht belegt.
