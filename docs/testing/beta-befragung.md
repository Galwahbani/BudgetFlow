# Wie kam BudgetFlow in der Beta an?

**BudgetFlow · Software Engineering · Ghaleb Al-Wahbani · 16.12.2026**

In allen sieben Fragebögen erhielt BudgetFlow für den Gesamteindruck **5 von 5 Punkten**. Auf die Frage „Würdest du BudgetFlow im Alltag nutzen?“ lauteten die Antworten fünfmal „Ja“, einmal „Vielleicht“ und einmal „Nein“.

Vom 13. bis 16. Dezember 2026 gingen sieben Fragebögen über Google Forms ein. Fünf wurden auf Arabisch und zwei auf Englisch ausgefüllt. Für die deutsche Fassung lagen keine Antworten vor.

## Bewertungen

| Merkmal | 5 | 4 | Nicht erprobt | Gültig | Mittel |
| --- | ---: | ---: | ---: | ---: | ---: |
| Q05 · Bedienbarkeit | 6 | 1 | 0 | 7 | 4,86 |
| Q06 · Design und Übersichtlichkeit | 6 | 1 | 0 | 7 | 4,86 |
| Q07 · Geschwindigkeit | 5 | 2 | 0 | 7 | 4,71 |
| Q08 · Verständlichkeit der Funktionen | 6 | 0 | 1 | 6 | 5,00 |
| Q09 · Darstellung auf dem Gerät | 5 | 1 | 1 | 6 | 4,83 |
| Q10 · Gesamteindruck | 7 | 0 | 0 | 7 | 5,00 |

Q05–Q10 · Die Antwortwerte 4 („gut“) und 5 („ausgezeichnet“) umfassen alle 40 numerischen Angaben. Zwei Angaben „nicht erprobt“ bleiben bei der Mittelwertbildung außen vor. Beispiel Q07 ergibt (5 × 5 + 2 × 4) / 7 = 4,71. Die Mittelwerte sind auf zwei Stellen gerundet.

Die Geschwindigkeit erhielt mit **4,71 Punkten** den niedrigsten Mittelwert. Fünf Antworten vergaben dafür eine 5 und zwei eine 4. Der Abstand zur Bedienbarkeit ergibt sich aus einer einzigen zusätzlichen 4. Ohne gemessene Ladezeiten lässt sich daraus kein Leistungsproblem ableiten.

## Technische Probleme und Nutzungsabsicht

| Frage | Antwort | Anzahl | Anteil |
| --- | ---: | ---: | ---: |
| Q11 · Probleme | Keine | 6 | 85,7 % |
| Q11 · Probleme | Kleinere | 1 | 14,3 % |
| Q12 · Nutzung im Alltag | Ja | 5 | 71,4 % |
| Q12 · Nutzung im Alltag | Vielleicht | 1 | 14,3 % |
| Q12 · Nutzung im Alltag | Nein | 1 | 14,3 % |

Sechs Antworten meldeten keine technischen Probleme, eine meldete kleinere Probleme. Die Freitexte enthalten dazu keine reproduzierbare Fehlerbeschreibung. Offen bleibt, welche Funktion betroffen war.

## Testumgebung und Funktionsauswahl

Sechs Tests erfolgten laut Rückmeldung am Smartphone, einer am Computer. Genannt wurden iOS/iPadOS (4), Android (2) und macOS (1) sowie Safari (5) und Chrome (2).

Sechs der sieben Fragebögen enthielten Angaben zu getesteten Funktionen. Mehrfachauswahl war möglich. Die 29 Nennungen geben an, was ausprobiert wurde. Ob ein Test erfolgreich war, blieb offen.

| Bereich | Nennungen von 6 |
| --- | ---: |
| Registrierung | 4 |
| Transaktionen | 4 |
| Budgets | 4 |
| Profileinstellungen | 4 |
| Kategorien | 3 |
| Auswertungen | 3 |
| Prognosen | 3 |
| Sparziele | 2 |
| Sprache und Darstellung | 2 |

## Freitext und Entscheidung

Drei Freitexte lobten die einfache Bedienung, das Design, die Genauigkeit, den störungsfreien Ablauf und die Übersicht über tägliche und monatliche Einnahmen und Ausgaben.

Eine Antwort wünschte eine Währungswahl, etwa für den Jemen-Rial oder den US-Dollar. Eine weitere sah keinen Änderungsbedarf. Fünf Felder blieben leer.

BudgetFlow rechnet gemäß [CON-08](../requirements/constraints.md) in Euro. Eine zusätzliche Sprache ändert die Formatierung. Eine weitere Währung würde auch die Bedeutung gespeicherter Beträge verändern. Vor einer Umsetzung wäre zu klären, ob eine feste Kontowährung genügt oder ob Beträge mit datierten Wechselkursen umgerechnet werden sollen.

Sparziele sowie Sprache und Darstellung wurden am seltensten genannt. Im Folgetest könnten Teilnehmende einen Sparbeitrag über dem Zielbetrag erklären und nach einem Sprachwechsel Betrag und Währung prüfen. Bei Fehlern sollten sie den letzten Schritt, das erwartete und das tatsächliche Ergebnis festhalten.

## Datenbasis und Aussagegrenzen

Die Auswertung zählt Einsendungen. Ob jede von einer anderen Person stammt, lässt sich nicht prüfen. Sechs Antworten gingen vor der V9-Bereitstellung am 15.12. ein, eine danach. Der Export nennt keine getestete Version. Die Ergebnisse erlauben weder eine repräsentative Aussage noch einen Vorher-nachher-Vergleich.

Quelle · BudgetFlow – Beta Feedback, Google Forms, Q01–Q14. Sprachfassungen wurden über die Fragenummern zusammengeführt und Freitexte sinngemäß ins Deutsche übertragen. Der technische Einzelbericht vom 14.12. wird separat ausgewertet.

Die [technische Rückmeldung](praxistest.md) und die [Änderungsanalyse](feedback-aenderungen.md) ergänzen die Befragung. Die [Testnachweise](documentation-v9.md) dokumentieren die Prüfung der Implementierung. Die Befragung wird getrennt von diesen Nachweisen gezählt.

Die Originaldatei, Einzelantworten, Benutzernamen und Zeitstempel sind in der Zusammenstellung nicht enthalten.
