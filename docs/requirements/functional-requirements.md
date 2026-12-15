# Funktionale Anforderungen

> Die REQ- und BR-IDs der akademischen Basis bleiben erhalten. Die nachträglichen Präzisierungen und Erweiterungen sind im [Evolutionsbericht](../evolution/beta-2026-12-15.md) mit eigenen EV-IDs dokumentiert.

## 1. Ziel und Grundlage

Dieses Dokument beschreibt die funktionalen Anforderungen
an BudgetFlow auf Basis der Produktvision, der
Stakeholderanalyse und des Systemkontexts.

Die Anforderungen werden durch eindeutige IDs
identifiziert und den jeweiligen Funktionsbereichen
zugeordnet.

Methodische Grundlage ist Kapitel 2 des Kursbuchs,
insbesondere die Beschreibung detaillierter
funktionaler Anforderungen.

## 2. Funktionsbereiche (Epics)

| ID | Epic | Ziel |
|---|---|---|
| EP-01 | Transaktionsverwaltung | Einnahmen und Ausgaben nachvollziehbar erfassen und verwalten |
| EP-02 | Kategorienverwaltung | Finanzdaten sinnvoll gruppieren |
| EP-03 | Finanzübersicht | Die finanzielle Situation transparent darstellen |
| EP-04 | Budgetverwaltung | Ausgaben planen und Budgetgrenzen überwachen |

## 3. Detaillierte Anforderungen

### REQ-01 – Einnahmen erfassen

- Epic: EP-01
- Quelle: QS-01
- Priorität: Must
- Begründung: Einnahmen bilden die Grundlage der Finanzübersicht.

Das System muss dem Nutzer ermöglichen, eine Einnahme
mit Betrag, Datum, Einnahmenkategorie und optionaler
Beschreibung zu erfassen.

Wenn alle Eingaben gültig sind, muss das System die
Einnahme speichern und in der Transaktionsliste anzeigen.

### REQ-02 – Ausgaben erfassen

- Epic: EP-01
- Quelle: QS-01
- Priorität: Must
- Begründung: Die Erfassung von Ausgaben ermöglicht die Budgetkontrolle.

Das System muss dem Nutzer ermöglichen, eine Ausgabe
mit Betrag, Datum, Ausgabenkategorie und optionaler
Beschreibung zu erfassen.

Wenn alle Eingaben gültig sind, muss das System die
Ausgabe speichern und in der Transaktionsliste anzeigen.

### REQ-03 – Transaktionen bearbeiten

- Epic: EP-01
- Quelle: QS-01
- Priorität: Must
- Begründung: Fehlerhafte Eingaben müssen korrigiert werden können.

Das System muss dem Nutzer ermöglichen, Betrag, Datum,
Kategorie und Beschreibung einer vorhandenen
Transaktion zu ändern.

Das System darf Änderungen nur bei gültigen Eingaben
speichern.

Der ursprüngliche Transaktionstyp (Einnahme oder
Ausgabe) bleibt bei der Bearbeitung unverändert.

### REQ-04 – Transaktionen löschen

- Epic: EP-01
- Quelle: QS-01
- Priorität: Must
- Begründung: Fehlerhafte oder nicht benötigte Einträge sollen entfernt werden können.

Das System muss dem Nutzer ermöglichen, eine vorhandene
Transaktion nach ausdrücklicher Bestätigung zu löschen.

Wenn der Nutzer den Löschvorgang abbricht, muss die
Transaktion unverändert erhalten bleiben.

### REQ-05 – Kategorien verwalten

- Epic: EP-02
- Quelle: QS-01
- Priorität: Must
- Begründung: Kategorien ermöglichen strukturierte Finanzanalysen.

Das System muss bei der erstmaligen Nutzung
vordefinierte Einnahmen- und Ausgabenkategorien
bereitstellen.

Vordefinierte Einnahmenkategorien:

- Gehalt
- Sozialleistungen
- Sonstige Einnahmen

Vordefinierte Ausgabenkategorien:

- Wohnen
- Lebensmittel
- Mobilität
- Gesundheit
- Freizeit
- Sonstige Ausgaben

Vordefinierte Kategorien dürfen nicht umbenannt
oder gelöscht werden.

Das System muss dem Nutzer ermöglichen, eigene
Kategorien mit einem Namen und einem Typ
(Einnahme oder Ausgabe) anzulegen.

Eigene Kategorien müssen umbenannt werden können.

Das Löschen einer eigenen Kategorie ist nur zulässig,
wenn keine Transaktionen oder Budgets auf diese
Kategorie verweisen.

### REQ-06 – Monatliche Finanzübersicht

- Epic: EP-03
- Quelle: QS-01
- Priorität: Must
- Begründung: Der Nutzer benötigt einen Überblick über seine monatlichen Finanzen.

Wenn der Nutzer einen Kalendermonat auswählt,
muss das System die Summe der Einnahmen, die Summe
der Ausgaben und den Saldo dieses Monats anzeigen.

Der Saldo entspricht der Differenz zwischen
Einnahmen und Ausgaben.

### REQ-07 – Monatliche Kategorie-Budgets

- Epic: EP-04
- Quelle: QS-01
- Priorität: Must
- Begründung: Ausgaben sollen gezielt nach Kategorien begrenzt werden können.

Das System muss dem Nutzer ermöglichen, für eine
Ausgabenkategorie und einen Kalendermonat eine
Budgetgrenze festzulegen.

Pro Kategorie und Kalendermonat darf höchstens ein
Budget existieren.

Der Nutzer muss vorhandene Budgetgrenzen ändern
und löschen können.

### REQ-08 – Budgetstatus und Überschreitungen

- Epic: EP-04
- Quelle: QS-01
- Priorität: Must
- Begründung: Der Nutzer soll Budgetüberschreitungen erkennen können.

Das System muss für jedes festgelegte Budget die
Budgetgrenze, die tatsächlichen Ausgaben und den
verbleibenden Betrag anzeigen.

Wenn die tatsächlichen Ausgaben die Budgetgrenze
überschreiten, muss das System die Überschreitung
sichtbar kennzeichnen.

Wenn kein Budget für den gewählten Zeitraum
festgelegt wurde, muss das System darauf hinweisen.
Eine Budgetüberschreitung darf in diesem Fall
nicht angezeigt werden.

### REQ-09 – Transaktionen filtern

- Epic: EP-01
- Quelle: QS-01
- Priorität: Should
- Begründung: Filter erleichtern das Auffinden von Transaktionen.

Das System soll dem Nutzer ermöglichen, die Liste
nach Zeitraum, Transaktionstyp und Kategorie
zu filtern.

Bei mehreren aktiven Filtern müssen alle
Filterbedingungen gleichzeitig erfüllt sein.

Der gewählte Zeitraum umfasst das Start- und Enddatum.

### REQ-10 – Grafische Auswertung

- Epic: EP-03
- Quelle: QS-01
- Priorität: Should
- Begründung: Grafische Darstellungen erleichtern den Vergleich von Finanzdaten.

Das System soll die Ausgaben des ausgewählten
Monats nach Kategorien grafisch darstellen.

Das System soll für das ausgewählte Jahr die
monatlichen Einnahmen und Ausgaben vergleichend
darstellen.

### REQ-11 – CSV-Export

- Epic: EP-01
- Quelle: QS-01 (optionale Projektidee)
- Priorität: Won't (v1.0)
- Begründung: Der Export ist für die Kernfunktionen nicht erforderlich.

Ein Export gespeicherter Transaktionen im CSV-Format
ist für Version 1.0 nicht vorgesehen.

### REQ-12 – Wiederkehrende Transaktionen

- Epic: EP-01
- Quelle: QS-01 (optionale Projektidee)
- Priorität: Won't (v1.0)
- Begründung: Die automatische Erzeugung wiederkehrender Buchungen erhöht die Komplexität.

Eine automatische Erzeugung wiederkehrender
Transaktionen ist für Version 1.0 nicht vorgesehen.

### REQ-13 – Jährliche Finanzübersicht

- Epic: EP-03
- Quelle: QS-01
- Priorität: Must
- Begründung: Der Nutzer soll seine finanzielle Entwicklung über ein Kalenderjahr nachvollziehen können.

Wenn der Nutzer ein Kalenderjahr auswählt,
muss das System die Summe der Einnahmen, die Summe
der Ausgaben und den Jahressaldo anzeigen.

### REQ-14 – Monatliches Gesamtbudget

- Epic: EP-04
- Quelle: QS-01
- Priorität: Must
- Begründung: Neben einzelnen Kategorien sollen auch die gesamten monatlichen Ausgaben kontrolliert werden können.

Das System muss dem Nutzer ermöglichen, eine
Budgetgrenze für sämtliche Ausgaben eines
Kalendermonats festzulegen.

Pro Kalendermonat darf höchstens ein Gesamtbudget
existieren.

Der Nutzer muss das Gesamtbudget ändern und
löschen können.

### REQ-15 – Transaktionen anzeigen

- Epic: EP-01
- Quelle: QS-01
- Priorität: Must
- Begründung: Gespeicherte Buchungen müssen nachvollziehbar sein.

Das System muss eine Liste der gespeicherten
Transaktionen mit Datum, Typ, Betrag, Kategorie
und vorhandener Beschreibung anzeigen.

Die Liste muss nach Transaktionsdatum absteigend
sortiert sein.

Wenn keine Transaktionen vorhanden sind, muss
das System einen entsprechenden Hinweis anzeigen.

### REQ-16 – Finanzprognose

- Epic: EP-03
- Quelle: Projekterweiterung durch den Entwickler (#37)
- Priorität: Could
- Begründung: Historische Finanzdaten können die zukünftige Haushaltsplanung unterstützen.

Das System soll dem Nutzer ermöglichen, eine
Finanzprognose für 3, 6 oder 12 Monate anzuzeigen.

Die Prognose basiert auf den durchschnittlichen
Einnahmen und Ausgaben der letzten drei
abgeschlossenen Kalendermonate.

Das System soll die erwarteten monatlichen Einnahmen,
Ausgaben und Salden sowie den kumulierten Saldo
des Prognosezeitraums anzeigen.

Die Ergebnisse sollen tabellarisch und grafisch
dargestellt werden.

Bei unzureichender Datengrundlage muss das System
einen verständlichen Hinweis anzeigen.

Die Berechnungsgrundlage und die Grenzen der
Prognose müssen für den Nutzer nachvollziehbar sein.

## 4. Übergreifende Geschäftsregeln

### BR-01 – Gültige Geldbeträge

Transaktionsbeträge und Budgetgrenzen müssen
größer als 0 EUR sein.

Sie dürfen höchstens zwei Nachkommastellen besitzen.

Ungültige Eingaben dürfen nicht gespeichert werden.
Das System muss eine verständliche Fehlermeldung anzeigen.

### BR-02 – Zuordnung von Kategorien

Einnahmen dürfen ausschließlich Einnahmenkategorien
zugeordnet werden.

Ausgaben dürfen ausschließlich Ausgabenkategorien
zugeordnet werden.

Jede Transaktion muss einer vorhandenen Kategorie
zugeordnet sein.

### BR-03 – Eindeutigkeit von Kategorien

Kategorienamen dürfen innerhalb desselben
Transaktionstyps nicht mehrfach vorkommen.

Groß- und Kleinschreibung sowie führende und
nachfolgende Leerzeichen werden bei der
Eindeutigkeitsprüfung nicht berücksichtigt.

Ein Kategoriename darf nach dem Entfernen
führender und nachfolgender Leerzeichen nicht leer sein.

### BR-04 – Berechnung des Saldos

Saldo = Summe der Einnahmen - Summe der Ausgaben

Existieren im ausgewählten Zeitraum keine
Transaktionen, beträgt der Saldo 0,00 EUR.

### BR-05 – Budgetberechnung

Verbleibendes Budget = Budgetgrenze - tatsächliche Ausgaben

Bei einem negativen verbleibenden Budget liegt
eine Budgetüberschreitung vor.

Bei einem verbleibenden Budget von genau 0 EUR
ist die Budgetgrenze erreicht, aber nicht überschritten.

Einnahmen werden bei der Berechnung der
Budgetauslastung nicht berücksichtigt.

### BR-06 – Unabhängigkeit der Budgets

Das Gesamtbudget berücksichtigt sämtliche Ausgaben
des ausgewählten Kalendermonats.

Ein Kategorie-Budget berücksichtigt ausschließlich
die Ausgaben der zugeordneten Kategorie innerhalb
desselben Monats.

Gesamtbudget und Kategorie-Budgets sind unabhängig
voneinander festlegbar.

### BR-07 – Zeitliche Zuordnung

Die Zuordnung zu Monaten und Jahren erfolgt anhand
des Datums der jeweiligen Transaktion.

Ein Kalendermonat beginnt am ersten Tag und endet
am letzten Tag des betreffenden Monats.

Ein Kalenderjahr umfasst den Zeitraum vom
1. Januar bis zum 31. Dezember.

### BR-08 – Konsistenz der Auswertungen

Nach dem erfolgreichen Erfassen, Bearbeiten oder
Löschen einer Transaktion müssen die betroffenen
Finanzübersichten und Budgetberechnungen beim
nächsten Aufruf den aktuellen Datenbestand
berücksichtigen.

### BR-09 – Prognoseberechnung

Die Berechnungsgrundlage umfasst die letzten drei
vollständig abgeschlossenen Kalendermonate.

Der aktuelle Monat und zukünftige Transaktionen
werden nicht in die Durchschnittsbildung einbezogen.

Jeder der drei historischen Monate muss mindestens
eine gespeicherte Transaktion enthalten.
Andernfalls wird keine Prognose erstellt.

Die durchschnittlichen monatlichen Einnahmen und
Ausgaben werden getrennt berechnet und auf zwei
Nachkommastellen kaufmännisch gerundet.

Prognostizierter Monatssaldo =
durchschnittliche Einnahmen - durchschnittliche Ausgaben

Kumulierter Prognosesaldo =
prognostizierter Monatssaldo × Anzahl der Prognosemonate

Die Prognose beginnt mit dem nächsten Kalendermonat.

Sie stellt eine rechnerische Schätzung und keinen
tatsächlichen Kontostand dar.

Durch die Prognose werden keine Transaktionen
erzeugt oder verändert.

## 5. Abgrenzung

Die Anforderungen REQ-11 und REQ-12 sind nicht
Bestandteil des geplanten Funktionsumfangs von v1.0.

Eine spätere Erweiterung ist über einen dokumentierten
Änderungsprozess möglich.

Qualitätsanforderungen und technische Randbedingungen
werden in separaten Dokumenten spezifiziert.
