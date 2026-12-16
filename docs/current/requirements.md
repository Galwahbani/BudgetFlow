# Geltende Anforderungen der Evolution · V9

Die [akademische Basis](../requirements/README.md) beschreibt den lokalen Einzelnutzerbetrieb. Die folgende Übersicht ergänzt die ursprünglichen IDs. Die [Matrix](../traceability.md) verbindet sie mit Umsetzung und Tests. Die Aufnahme in die benotete Abgabe ist gesondert zu entscheiden.

| Bereich | Prüffähiges Verhalten | Bezug |
|---|---|---|
| Beträge und Kategorien | Die Eingaben `12,50` und `12.50` ergeben denselben Centwert. Gruppierte Zahlen und neue Einzelbeträge über 1 Mio. EUR werden abgelehnt. Standardnamen sind je Typ in allen drei Sprachen reserviert. | EV-01–03, EV-07 |
| Budgetplanung | Ein Gesamtbudget oberhalb der erfassten Einnahmen und zu hohe Summen der Kategoriegrenzen lösen Hinweise aus. Beide Fälle bleiben speicherbar. | EV-04 |
| Sparplanung | Bei einem Ziel von 100 EUR und 130 EUR Ist-Wert bleiben 130 EUR sichtbar. Die Deckung erreicht 100 %, der Überschuss beträgt 30 EUR. Sparbeiträge verändern den Transaktionssaldo nicht. | EV-05 |
| Prognose | Fehlt in einem der drei abgeschlossenen Vormonate jede Buchung, liegt keine Prognose vor. Geplante Zuteilungen bleiben außerhalb des Prognosesaldos. | EV-06, REQ-16 |
| Zugang | Lokal ist kein Konto erforderlich. Online ist die Registrierung an eine Einladung gebunden. Konto A sieht keine Buchungen von Konto B. Fehler beim Anmelden lassen keinen Rückschluss auf das Vorhandensein eines Kontos zu. | EV-08/09 |
| Dashboard | Die letzten drei erfassten Buchungen bleiben bei einem Monatswechsel erhalten. Karte und Plus führen zur Liste bzw. zum Formular. Der interaktive Saldoverlauf folgt unmittelbar darunter. | EV-10 |
| Sichtschutz | Das Auge verbirgt Werte und Diagramme der Übersicht. Bei verfügbarem Sitzungsspeicher bleibt diese Wahl beim Neuladen des Tabs erhalten. | EV-11 |

Der JSON-Export im Online-Profil erfüllt eine andere Aufgabe als der zurückgestellte CSV-Export (REQ-11). Automatische wiederkehrende Buchungen (REQ-12) und E-Mail-Anmeldung gehören nicht zu V9. Für die technische Abgrenzung siehe [Architektur](architecture.md).
