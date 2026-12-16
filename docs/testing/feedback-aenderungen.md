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

**Nachweis** · [BudgetPlanningWarnings](../../src/BudgetFlow.Application/BudgetPlanningWarnings.cs) berechnet die Hinweise. [BudgetPlanningWarningTests](../../tests/BudgetFlow.IntegrationTests/BudgetPlanningWarningTests.cs) prüft im Fall `BudgetExceedsIncomeAndCategoryTotalExceedsOverall` beide Lücken, das Restbudget und den unveränderten Budgetstatus. Der negative Monatssaldo oben ist die ergänzende Handrechnung.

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

## Was noch zu prüfen ist

Der Bericht regt außerdem einen gemeinsamen Planungspuffer, Hinweise auf ähnliche Buchungen, eine verständlichere arabische Diagrammachse und besser beschriftete Schaltflächen an (S. 4 und 12–13). Diese Vorschläge benötigen eigene Abnahmekriterien. Bei der Prognose bleibt zu entscheiden, ob über die Monate erst am Ende gerundet werden soll. Sechsmal 783,33 € ergeben 4.699,98 € und damit zwei Cent weniger als die Rechnung mit dem ungerundeten Mittelwert.

**Prüfstand** · Die Zuordnung beruht auf dem [dokumentierten Prüflauf](documentation-v9.md), der [Nachweismatrix](../traceability.md) und dem Quellcode. Die früheren lokalen Tests und die externe Beobachtung sind getrennte Nachweise. Eine erneute Abnahme durch die Testperson ist nicht belegt.
