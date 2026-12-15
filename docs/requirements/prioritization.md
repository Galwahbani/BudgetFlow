# Priorisierung der Anforderungen

> Dieses Dokument beschreibt die ursprüngliche akademische Basis bzw. den damaligen Entwurfsstand. Ergänzungen und die Abgrenzung des optionalen Online-Betabetriebs siehe [Evolutionsbericht (15.12.2026)](../evolution/beta-2026-12-15.md). Historische Anforderungen und Nachweise bleiben erhalten.

## 1. Methode

Die Priorisierung erfolgt nach der MoSCoW-Methode.

- Must: Unverzichtbar für die vorgesehene Version.
- Should: Wichtig, aber bei begrenzter Entwicklungszeit
  gegenüber Must-Anforderungen nachrangig.
- Could: Wünschenswerte optionale Erweiterung.
- Won't: Nicht Bestandteil der vorgesehenen Version.

Die Priorisierung berücksichtigt:

- Nutzen für den privaten Nutzer
- Beitrag zur Produktvision
- Fachliche und technische Abhängigkeiten
- Implementierungs- und Testaufwand
- Risiken und verfügbare Entwicklungszeit

Ziel ist eine vollständige, konsistente und
überprüfbare Umsetzung der Kernfunktionen
anstelle eines möglichst großen Funktionsumfangs.

## 2. Funktionale Anforderungen

| ID | Anforderung | Priorität | Begründung |
|---|---|---|---|
| REQ-01 | Einnahmen erfassen | Must | Grundlage der Einnahmensummen und Salden |
| REQ-02 | Ausgaben erfassen | Must | Grundlage der Ausgabenanalyse und Budgetkontrolle |
| REQ-03 | Transaktionen bearbeiten | Must | Korrektur fehlerhafter Finanzdaten erforderlich |
| REQ-04 | Transaktionen löschen | Must | Fehlerhafte Buchungen müssen entfernt werden können |
| REQ-05 | Kategorien verwalten | Must | Voraussetzung für strukturierte Finanzdaten und Kategorie-Budgets |
| REQ-06 | Monatliche Finanzübersicht | Must | Zentraler Nutzen für die monatliche Haushaltsplanung |
| REQ-07 | Monatliche Kategorie-Budgets | Must | Wesentlicher Bestandteil der geplanten Budgetkontrolle |
| REQ-08 | Budgetstatus und Überschreitungen | Must | Erforderlich zur Bewertung festgelegter Budgetgrenzen |
| REQ-09 | Transaktionen filtern | Should | Verbessert die Übersicht, ist für die grundlegende Verwaltung aber nicht zwingend |
| REQ-10 | Grafische Auswertung | Should | Erleichtert die Interpretation, numerische Auswertungen bleiben jedoch nutzbar |
| REQ-11 | CSV-Export | Won't | Kein Bestandteil der zentralen Produktvision für v1.0 |
| REQ-12 | Wiederkehrende Transaktionen | Won't | Zusätzliche zeitabhängige Logik und erhöhter Testaufwand |
| REQ-13 | Jährliche Finanzübersicht | Must | Bestandteil der bestätigten Produktvision |
| REQ-14 | Monatliches Gesamtbudget | Must | Ermöglicht die Kontrolle aller monatlichen Ausgaben |
| REQ-15 | Transaktionen anzeigen | Must | Voraussetzung für nachvollziehbare Buchungen und deren Verwaltung |

| REQ-16 | Finanzprognose | Could | Unterstützt die zukünftige Haushaltsplanung, ist jedoch keine Voraussetzung für die Kernfunktionen |

## 3. Qualitätsanforderungen

| ID | Anforderung | Priorität | Begründung |
|---|---|---|---|
| NFR-01 | Performance | Should | Die konkrete Antwortzeit verbessert die Nutzung, eine geringe Abweichung verhindert nicht grundsätzlich die Kernfunktion |
| NFR-02 | Benutzbarkeit | Must | Die zentralen Funktionen müssen direkt erreichbar sein |
| NFR-03 | Datenpersistenz | Must | Ohne zuverlässige Speicherung verliert das Haushaltsbuch seinen Nutzen |
| NFR-04 | Datenschutz | Must | Finanzdaten sollen lokal verarbeitet werden |
| NFR-05 | Lokaler Zugriffsschutz | Must | Erforderliche Begrenzung der Erreichbarkeit bei fehlender Anmeldung |
| NFR-06 | Wartbarkeit | Must | Voraussetzung für verständlichen Entwurf und nachvollziehbare Änderungen |
| NFR-07 | Browserkompatibilität | Should | Erhöht die Flexibilität, mindestens ein unterstützter Browser bleibt erforderlich |
| NFR-08 | Testbarkeit | Must | Erforderlich für reproduzierbare Prüfung der fachlichen Kernlogik |

## 4. Randbedingungen

Alle Randbedingungen CON-01 bis CON-15
sind als Must klassifiziert.

Die individuellen Begründungen befinden sich
im Dokument [Randbedingungen](constraints.md).

## 5. Zusammenfassung

| Anforderungstyp | Must | Should | Could | Won't | Gesamt |
|---|---:|---:|---:|---:|---:|
| Funktionale Anforderungen | 11 | 2 | 1 | 2 | 16 |
| Qualitätsanforderungen | 6 | 2 | 0 | 0 | 8 |
| Randbedingungen | 15 | 0 | 0 | 0 | 15 |
| Gesamt | 32 | 4 | 1 | 2 | 39 |

Geschäftsregeln BR-01 bis BR-09 konkretisieren
die Anforderungen und erhalten deshalb keine
separate MoSCoW-Priorität.

Ihre Verbindlichkeit ergibt sich aus den
zugehörigen Anforderungen.

## 6. Umgang mit Änderungen

Neue oder geänderte Anforderungen werden
hinsichtlich Nutzen, Aufwand, Risiken und
Abhängigkeiten bewertet.

Eine Änderung der Priorität muss begründet
und über GitHub nachvollziehbar dokumentiert werden.

Betroffene Anforderungs-, Architektur-,
Entwurfs-, Implementierungs- und Testartefakte
werden entsprechend angepasst.

## 7. Methodische Grundlage

Kursbuch: Software Engineering – An Introduction to
Key Activities, Processes, and Tools.

Kapitel 2: Requirements Engineering,
insbesondere Requirements Prioritization.

Die MoSCoW-Methode wird entsprechend dem
Priorisierungsvorschlag der Projektaufgabe eingesetzt.
