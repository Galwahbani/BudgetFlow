# Interaktion und Darstellung · v1.0-rc3

Der [ursprüngliche UI-Entwurf](../design/ui-ux-design.md) dokumentiert den damaligen Stand. Die heutige Navigation führt zu Übersicht, Transaktionen, Kategorien, Budgets, Auswertungen, Prognose und Plan. Die gemeinsame [Razor-Vorlage](../../src/BudgetFlow.Web/Pages/Shared/_Layout.cshtml) definiert die Reihenfolge. Hilfe und Datenschutz sind im Online-Modus auch vor der Anmeldung erreichbar.

## Zwei Sichten auf dieselben Daten

Die [Desktopansicht mit Beispiel](user-guide.md) zeigt oben die Kennzahlen des gewählten Monats. Darunter verbindet die Karte für die letzten Einträge zwei getrennte Ziele. Die Kartenfläche führt zur Liste und das Plus direkt zum Formular. Der interaktive SVG-Saldoverlauf folgt als nächstes Element. Mit der Maus lassen sich Tageswerte einsehen. Bei Tastaturfokus wählt die Pos1-Taste den ersten Punkt, die Pfeiltasten wechseln den Tag und Escape beendet die Auswahl. Das Chart.js-Diagramm zur Ausgabenverteilung hat eine andere Aufgabe und bleibt separat.

| Situation | Erwartetes Verhalten |
|---|---|
| Noch keine Buchung | Hinweis anstelle leerer Zeilen, Plus erreichbar |
| Monat ohne Buchung | Leerer Monatsverlauf, gegebenenfalls Einträge aus anderen Monaten |
| Sichtschutz an | Finanzdetails und zugehörige Tabellen auch für assistive Technik ausgeblendet, Status über `aria-pressed` verfügbar |
| Fehler im Registrierungsformular | Feldbezogene Hinweise und Fokus am ersten Fehler. Passwort, Bestätigung und Einladung nach Serverablehnung erneut eingeben. |
| Anmeldung abgewiesen | Generische Rückmeldung schützt Angaben über Kontobestand und Sperrstatus. |

## Sprache, Kontrast und schmale Bildschirme

Deutsch, Englisch und Arabisch stehen über die Sprachauswahl zur Verfügung. Die arabische Oberfläche liest sich von rechts nach links. Die Zeitachse des Saldoverlaufs verläuft in allen drei Sprachen vom Monatsbeginn links bis zum letzten angezeigten Tag rechts. Beträge erscheinen in allen Sprachen in EUR. Die Themenwahl wird lokal im Browser gespeichert, der Sichtschutz nur im Tab.

Bei aktivem JavaScript zeigt das Textfeld für das Buchungsdatum `TT.MM.JJJJ` an. Der Server akzeptiert auch `JJJJ-MM-TT`. Für Zieltermine und Sparbeiträge verwendet die Sparplanung native Datumsfelder. Browser und Geräteeinstellungen bestimmen deren Anzeige. Der Browser übermittelt das Datum als `JJJJ-MM-TT`. [Datumsformatierung](../../src/BudgetFlow.Web/wwwroot/js/date-picker.js) · [Buchungsdatum](../../src/BudgetFlow.Web/Pages/Transactions/Index.cshtml.cs) · [Zieltermin](../../src/BudgetFlow.Web/Pages/Plan/_GoalFields.cshtml) · [Sparbeiträge](../../src/BudgetFlow.Web/Pages/Plan/Index.cshtml)

<p align="center"><img src="images/dashboard-ar.png" width="325" alt="Arabische Mobilansicht im dunklen Modus mit nachträglich erfasster Novemberbuchung und Dezemberverlauf"></p>

Die Abbildung und die Desktopansicht im Bedienleitfaden zeigen die historische V9 mit denselben drei fiktiven Buchungen. Die Korrektur der arabischen Zeitachse in v1.0-rc1 ist in [EV-07](requirements.md) beschrieben. Die [Browserprüfung](../../tests/browser/dashboard.py) prüft 320, 390 und 1440 Pixel in beiden Betriebsarten und Farbschemata. Die Layoutprüfung deckt keine vollständige Barrierefreiheitsprüfung ab.
