# Interaktion und Darstellung · V9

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

Deutsch, Englisch und Arabisch stehen über die Sprachauswahl zur Verfügung. Arabisch nutzt Rechts-nach-links-Layout und eine RTL-Stilvorlage. Die Betragsdarstellung hängt von der Sprache ab. Die manuelle Datumseingabe folgt in allen drei Sprachen dem Format Tag.Monat.Jahr. Die Themenwahl wird lokal im Browser gespeichert, der Sichtschutz nur im Tab.

<p align="center"><img src="images/dashboard-ar.png" width="325" alt="Arabische Mobilansicht im dunklen Modus mit nachträglich erfasster Novemberbuchung und Dezemberverlauf"></p>

Beide Abbildungen stammen aus einer isolierten lokalen V9-Instanz mit denselben drei fiktiven Buchungen. Die [Browserprüfung](../../tests/browser/dashboard.py) prüft 320, 390 und 1440 Pixel in beiden Betriebsarten und Farbschemata. Die Layoutprüfung deckt keine vollständige Barrierefreiheitsprüfung ab.
