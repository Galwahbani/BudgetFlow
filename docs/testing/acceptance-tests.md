# Systematische Akzeptanztests

> Historischer Prüfbericht zum jeweils angegebenen Stand. Aktuelle lokale Regression vom 15.12.2026: [Evolutions- und Prüfbericht](../evolution/beta-2026-12-15.md). Die damaligen Messreihen werden nicht als neu ausgeführt dargestellt.

## 1. Zielsetzung

Die Akzeptanztests überprüfen, ob BudgetFlow die
spezifizierten funktionalen Anforderungen erfüllt.

Grundlage sind die 14 User Stories und 67 Akzeptanzkriterien
aus der Anforderungsdokumentation.

- [User Stories und Akzeptanzkriterien](../requirements/user-stories.md)
- [Funktionale Anforderungen](../requirements/functional-requirements.md)

REQ-11 und REQ-12 sind nicht Bestandteil von v1.0.

## 2. Testumgebung

- Testbeginn: 06.12.2026
- Ausgangsversion: Commit e4d3191
- Plattform: macOS
- Browser: Safari
- Laufzeitumgebung: .NET 10
- Datenbank: Separate SQLite-Testdatenbank
- Testdaten: Ausschließlich fiktive Finanzdaten

## 3. Testmethodik

Verwandte Akzeptanzkriterien werden in gemeinsamen
Testszenarien überprüft.

Die jeweiligen Ausgangsbedingungen werden berücksichtigt.

Bereits vorhandene Unit- und Integrationstests können
als Nachweis verwendet werden, sofern sie das betreffende
Akzeptanzkriterium tatsächlich abdecken.

Benutzerinteraktionen und die visuelle Darstellung
werden ergänzend im Browser geprüft.

## 4. Ergebnisstatus

| Status | Bedeutung |
|---|---|
| Offen | Noch nicht überprüft |
| Bestanden | Erwartetes Ergebnis nachgewiesen |
| Fehlgeschlagen | Abweichung vom erwarteten Ergebnis |
| Blockiert | Prüfung derzeit nicht durchführbar |

## 5. Akzeptanzkriterien und Prüfergebnisse

### US-01 – Einnahmen erfassen

Anforderung: REQ-01

| ID | Akzeptanzkriterium | Status | Nachweis / Ist-Ergebnis |
|---|---|---|---|
| AC-01-01 | Gültige Einnahme | Bestanden | AT-02: Gültige Einnahme über 2.500,00 EUR gespeichert und angezeigt. |
| AC-01-02 | Ungültiger Betrag | Bestanden | AT-02: Alle drei ungültigen Einnahmebeträge abgelehnt. |
| AC-01-03 | Falscher Kategorietyp | Bestanden | AT-10: Integrationstest CreateAsync_CategoryTypeMismatch_IsRejected(5, 0) bestanden; keine Transaktion gespeichert. |
| AC-01-04 | Optionale Beschreibung | Bestanden | AT-02: Einnahme ohne Beschreibung erfolgreich gespeichert. |
| AC-01-05 | Fehlende Pflichtangabe | Bestanden | AT-02: Speichern bei fehlenden Pflichtangaben verhindert. |

### US-02 – Ausgaben erfassen

Anforderung: REQ-02

| ID | Akzeptanzkriterium | Status | Nachweis / Ist-Ergebnis |
|---|---|---|---|
| AC-02-01 | Gültige Ausgabe | Bestanden | AT-02: Gültige Ausgabe über 25,50 EUR gespeichert und angezeigt. |
| AC-02-02 | Ungültiger Betrag | Bestanden | AT-02: Alle drei ungültigen Ausgabebeträge abgelehnt. |
| AC-02-03 | Falscher Kategorietyp | Bestanden | AT-10: Integrationstest CreateAsync_CategoryTypeMismatch_IsRejected(1, 1) bestanden; keine Transaktion gespeichert. |
| AC-02-04 | Abbruch | Bestanden | AT-02: Abgebrochene Erfassung erzeugt keine Transaktion. |
| AC-02-05 | Optionale Beschreibung | Bestanden | AT-02: Ausgabe ohne Beschreibung erfolgreich gespeichert. |
| AC-02-06 | Fehlende Pflichtangabe | Bestanden | AT-02: Speichern bei fehlenden Pflichtangaben verhindert. |

### US-03 – Transaktionen bearbeiten

Anforderung: REQ-03

| ID | Akzeptanzkriterium | Status | Nachweis / Ist-Ergebnis |
|---|---|---|---|
| AC-03-01 | Gültige Bearbeitung | Bestanden | AT-03: Betrag auf 30,00 EUR geändert; keine zusätzliche Transaktion. |
| AC-03-02 | Weitere bearbeitbare Angaben | Bestanden | AT-03: Datum, Kategorie und Beschreibung erfolgreich geändert. |
| AC-03-03 | Ungültige Bearbeitung | Bestanden | AT-03: Negativer Betrag abgelehnt; ursprünglicher Betrag erhalten. |
| AC-03-04 | Unveränderlicher Transaktionstyp | Bestanden | AT-03: Ursprünglicher Transaktionstyp bei Bearbeitung unveränderlich. |
| AC-03-05 | Aktualisierung der Auswertungen | Bestanden | AT-03: Finanzübersichten und Budgetstatus nach Bearbeitung aktualisiert. |

### US-04 – Transaktionen löschen

Anforderung: REQ-04

| ID | Akzeptanzkriterium | Status | Nachweis / Ist-Ergebnis |
|---|---|---|---|
| AC-04-01 | Bestätigte Löschung | Bestanden | AT-03: Bestätigte Löschung erfolgreich durchgeführt. |
| AC-04-02 | Abgebrochene Löschung | Bestanden | AT-03: Abgebrochene Löschung erhält die Transaktion unverändert. |
| AC-04-03 | Aktualisierung der Auswertungen | Bestanden | AT-03: Ausgaben nach Löschung 0,00 EUR; Gesamtbudget verbleibend 100,00 EUR. |

### US-09 – Transaktionen filtern

Anforderung: REQ-09

| ID | Akzeptanzkriterium | Status | Nachweis / Ist-Ergebnis |
|---|---|---|---|
| AC-09-01 | Zeitraumfilter | Bestanden | AT-05: Zeitraumfilter berücksichtigt Start- und Enddatum einschließlich. |
| AC-09-02 | Kombinierte Filter | Bestanden | AT-05: Zeitraum, Transaktionstyp und Kategorie erfolgreich kombiniert. |
| AC-09-03 | Keine passenden Transaktionen | Bestanden | AT-05: Verständlicher Hinweis bei fehlenden passenden Transaktionen. |

### US-13 – Transaktionen anzeigen

Anforderung: REQ-15

| ID | Akzeptanzkriterium | Status | Nachweis / Ist-Ergebnis |
|---|---|---|---|
| AC-13-01 | Vollständige Darstellung | Bestanden | AT-05: Datum, Typ, Betrag, Kategorie und vorhandene Beschreibung angezeigt. |
| AC-13-02 | Sortierung | Bestanden | AT-05: Transaktionen nach Datum absteigend sortiert. |
| AC-13-03 | Leere Transaktionsliste | Bestanden | AT-01: Leere Transaktionsliste mit verständlichem Hinweis. |

### US-05 – Kategorien verwalten

Anforderung: REQ-05

| ID | Akzeptanzkriterium | Status | Nachweis / Ist-Ergebnis |
|---|---|---|---|
| AC-05-01 | Vordefinierte Kategorien | Bestanden | AT-01: Alle neun vordefinierten Kategorien vorhanden. |
| AC-05-02 | Eigene Kategorie anlegen | Bestanden | AT-04: Eigene Kategorie Kleidung angelegt und bei Transaktionen auswählbar. |
| AC-05-03 | Doppelte Kategorien | Bestanden | AT-04: Doppelter Kategoriename trotz abweichender Schreibweise und Leerzeichen abgelehnt. |
| AC-05-04 | Eigene Kategorie umbenennen | Bestanden | AT-04: Umbenennung in Bekleidung erfolgreich; Transaktionszuordnung erhalten. |
| AC-05-05 | Unbenutzte Kategorie löschen | Bestanden | AT-04: Nicht referenzierte Kategorie erfolgreich gelöscht. |
| AC-05-06 | Verwendete Kategorie löschen | Bestanden | AT-04: Löschung sowohl bei Transaktions- als auch bei Budgetreferenzen verhindert. |
| AC-05-07 | Schutz vordefinierter Kategorien | Bestanden | AT-04: Vordefinierte Kategorie vor Umbenennung und Löschung geschützt. |
| AC-05-08 | Leerer Kategoriename | Bestanden | AT-04: Leere und ausschließlich aus Leerzeichen bestehende Namen abgelehnt. |

### US-06 – Monatliche Finanzübersicht

Anforderung: REQ-06

| ID | Akzeptanzkriterium | Status | Nachweis / Ist-Ergebnis |
|---|---|---|---|
| AC-06-01 | Monatsberechnung | Bestanden | AT-08: Einnahmen 2.500,00 EUR, Ausgaben 1.670,00 EUR, Saldo 830,00 EUR. |
| AC-06-02 | Zeitliche Abgrenzung | Bestanden | AT-08: Ausschließlich Ausgaben des ausgewählten Monats berücksichtigt. |
| AC-06-03 | Monat ohne Transaktionen | Bestanden | AT-01: November 2026 – Einnahmen, Ausgaben und Saldo jeweils 0,00 EUR. |
| AC-06-04 | Negativer Saldo | Bestanden | AT-08: Negativer Monatssaldo von -150,00 EUR korrekt angezeigt. |

### US-10 – Grafische Auswertung

Anforderung: REQ-10

| ID | Akzeptanzkriterium | Status | Nachweis / Ist-Ergebnis |
|---|---|---|---|
| AC-10-01 | Monatliche Kategorienauswertung | Bestanden | AT-08: Grafische Darstellung Lebensmittel 300,00 EUR und Wohnen 900,00 EUR. |
| AC-10-02 | Jährlicher Vergleich | Bestanden | AT-08: Monatsvergleich im Jahr 2028 mit korrekten Werten für alle zwölf Monate. |

### US-11 – Jährliche Finanzübersicht

Anforderung: REQ-13

| ID | Akzeptanzkriterium | Status | Nachweis / Ist-Ergebnis |
|---|---|---|---|
| AC-11-01 | Jahresberechnung | Bestanden | AT-08: Jahreseinnahmen 30.000,00 EUR, Jahresausgaben 24.000,00 EUR, Saldo 6.000,00 EUR. |
| AC-11-02 | Jahresgrenzen | Bestanden | AT-08: Jahresgrenzen anhand des Jahres 2029 geprüft; Ausgabensumme 500,00 EUR. |
| AC-11-03 | Jahr ohne Transaktionen | Bestanden | AT-01: Jahresübersicht 2026 – alle drei Summen 0,00 EUR. |

### US-14 – Finanzprognose

Anforderung: REQ-16

| ID | Akzeptanzkriterium | Status | Nachweis / Ist-Ergebnis |
|---|---|---|---|
| AC-14-01 | Positive Prognose | Bestanden | AT-09: Monatssaldo 1.400,00 EUR und kumulierter Saldo 8.400,00 EUR. |
| AC-14-02 | Negativer und ausgeglichener Saldo | Bestanden | AT-09: Ausgeglichene und negative Prognosen korrekt berechnet. |
| AC-14-03 | Unzureichende Datengrundlage | Bestanden | AT-01: Hinweis auf unzureichende Datengrundlage; keine Prognose. |
| AC-14-04 | Zeitliche Abgrenzung | Bestanden | AT-09: September bis November 2026 berücksichtigt; Prognosebeginn Januar 2027. |
| AC-14-05 | Prognosezeitraum | Bestanden | AT-09: Prognosezeiträume 3, 6 und 12 Monate korrekt; 5 Monate abgelehnt. |
| AC-14-06 | Darstellung und Transparenz | Bestanden | AT-09: Tabellen, Diagramme und Berechnungsgrundlage geprüft; Datenbestand unverändert. |

### US-07 – Monatliche Kategorie-Budgets

Anforderung: REQ-07

| ID | Akzeptanzkriterium | Status | Nachweis / Ist-Ergebnis |
|---|---|---|---|
| AC-07-01 | Kategorie-Budget anlegen | Bestanden | AT-06: Lebensmittelbudget über 400,00 EUR für November erfolgreich angelegt. |
| AC-07-02 | Doppeltes Budget | Bestanden | AT-06: Doppeltes Kategorie-Budget für denselben Monat abgelehnt. |
| AC-07-03 | Budget bearbeiten | Bestanden | AT-06: Budgetgrenze erfolgreich auf 450,00 EUR geändert. |
| AC-07-04 | Budget löschen | Bestanden | AT-06: Kategorie-Budget gelöscht; zugehörige Ausgaben erhalten. |
| AC-07-05 | Ungültiges Kategorie-Budget | Bestanden | AT-06: Ungültige Beträge abgelehnt; Einnahmenkategorien nicht auswählbar. |
| AC-07-06 | Unabhängige Kalendermonate | Bestanden | AT-06: Novemberbudget 400,00 EUR und Dezemberbudget 500,00 EUR unabhängig gespeichert. |

### US-08 – Budgetstatus prüfen

Anforderung: REQ-08

| ID | Akzeptanzkriterium | Status | Nachweis / Ist-Ergebnis |
|---|---|---|---|
| AC-08-01 | Budget nicht ausgeschöpft | Bestanden | AT-07: Bei 300,00 EUR Ausgaben verbleiben 100,00 EUR. |
| AC-08-02 | Budgetgrenze erreicht | Bestanden | AT-07: Budgetgrenze exakt erreicht; keine Überschreitung. |
| AC-08-03 | Budget überschritten | Bestanden | AT-07: Verbleibender Betrag -20,00 EUR; Überschreitung sichtbar. |
| AC-08-04 | Kein Budget vorhanden | Bestanden | AT-01: Keine Budgets und keine Überschreitungsanzeige. |
| AC-08-05 | Unabhängige Budgetauswertung | Bestanden | AT-07: Gesamtbudget verbleibend 130,00 EUR; Lebensmittelbudget -20,00 EUR. |
| AC-08-06 | Einnahmen beeinflussen das Budget nicht | Bestanden | AT-07: Einnahmen beeinflussen die Budgetberechnung nicht; 300,00 EUR verbleibend. |
| AC-08-07 | Nur eine Budgetart vorhanden | Bestanden | AT-07: Beide Budgetarten werden auch einzeln korrekt ausgewertet. |
| AC-08-08 | Budget ohne Ausgaben | Bestanden | AT-07: Ohne Ausgaben verbleibt die vollständige Budgetgrenze von 400,00 EUR. |

### US-12 – Monatliches Gesamtbudget

Anforderung: REQ-14

| ID | Akzeptanzkriterium | Status | Nachweis / Ist-Ergebnis |
|---|---|---|---|
| AC-12-01 | Gesamtbudget anlegen | Bestanden | AT-06: Gesamtbudget über 1.800,00 EUR erfolgreich angelegt. |
| AC-12-02 | Doppeltes Gesamtbudget | Bestanden | AT-06: Doppeltes Gesamtbudget für denselben Monat abgelehnt. |
| AC-12-03 | Gesamtbudget bearbeiten | Bestanden | AT-06: Gesamtbudget erfolgreich auf 2.000,00 EUR geändert. |
| AC-12-04 | Gesamtbudget löschen | Bestanden | AT-06: Gesamtbudget gelöscht; Kategorie-Budgets und Transaktionen erhalten. |
| AC-12-05 | Ungültige Budgetgrenze | Bestanden | AT-06: Alle drei ungültigen Gesamtbudgetgrenzen abgelehnt. |

## 6. Festgestellte Abweichungen

AT-01: Keine Abweichungen festgestellt.

AT-02: Alle neun geprüften Akzeptanzkriterien bestanden.

### UI-V01 – Monatsauswahl auf der Startseite

Bei der manuellen Prüfung wurde festgestellt,
dass die Startseite ausschließlich den aktuellen
Kalendermonat darstellt.

Die Auswahl anderer Monate ist bereits über
den Bereich Auswertungen möglich.

Zur Verbesserung der Benutzerfreundlichkeit soll
die Startseite ebenfalls eine Monatsauswahl erhalten.
Der aktuelle Monat bleibt die Standardeinstellung.

Die Monatsauswahl wurde implementiert und anschließend
in der isolierten Testumgebung überprüft.

Prüfergebnisse:

- Aktueller Monat als Standardeinstellung: Bestanden
- Korrekte Finanzwerte des ausgewählten Monats: Bestanden
- Aktualisierung der Diagramme: Bestanden
- Navigation zum vorherigen und nächsten Monat: Bestanden
- Auswahl von Monat und Jahr: Bestanden
- Rückkehr zum aktuellen Monat: Bestanden
- Darstellung eines Monats ohne Transaktionen: Bestanden
- Light- und Dark-Mode: Bestanden
- Responsive Darstellung bei 390 und 320 Pixeln: Bestanden
- Manipulation ungültiger Monatsparameter in der URL:
  Nicht manuell geprüft.

Status: Umgesetzt und im vorgesehenen Bedienumfang
erfolgreich überprüft.

Die Verbesserung verändert die bestehenden 67
Akzeptanzkriterien nicht.


AT-03: Alle acht geprüften Akzeptanzkriterien bestanden. Keine Abweichungen festgestellt.

AT-04: Alle sieben geprüften Akzeptanzkriterien bestanden. Keine Abweichungen festgestellt.

AT-05: Alle fünf geprüften Akzeptanzkriterien bestanden. Keine Abweichungen festgestellt.

AT-06: Alle elf geprüften Akzeptanzkriterien bestanden. Keine Abweichungen festgestellt.

AT-07: Alle sieben geprüften Akzeptanzkriterien bestanden. Keine Abweichungen festgestellt.

AT-08: Alle sieben geprüften Akzeptanzkriterien bestanden.
Keine funktionalen Abweichungen festgestellt.

Für AC-10-02 wurde das Jahr 2028 und für AC-11-02
das Jahr 2029 verwendet, um Überschneidungen mit
vorhandenen Testdaten zu vermeiden. Die jeweiligen
Berechnungs- und Grenzbedingungen bleiben gleichwertig.

### UI-V02 – Farbige Darstellung des Monatssaldos

Bei der Prüfung wurde eine Verbesserung der visuellen
Kennzeichnung des Monatssaldos vorgeschlagen:

- Positiver Saldo: Grün
- Ausgeglichener Saldo: Gelb
- Negativer Saldo: Rot

Die farbliche Darstellung wurde implementiert.

Prüfergebnisse:

- Positiver Monatssaldo in Grün: Bestanden
- Negativer Monatssaldo in Rot: Bestanden
- Ausgeglichener Monatssaldo in Gelb: Bestanden
- Farblich konsistente Prozentanzeige: Bestanden
- Darstellung im Light-Mode: Bestanden
- Darstellung im Dark-Mode: Bestanden

Status: Umgesetzt und erfolgreich überprüft.

AT-09: Alle fünf geprüften Akzeptanzkriterien bestanden.
Keine funktionalen Abweichungen festgestellt.

Die Unveränderlichkeit der gespeicherten Daten
wurde durch den Vergleich der Prüfsummen
des logischen SQLite-Datenbestands überprüft.

### AT-10 – Technische Überprüfung

Die Zuordnung einer Einnahme zu einer Ausgabenkategorie
sowie einer Ausgabe zu einer Einnahmenkategorie wird
durch die Anwendungsschicht verhindert.

Der vorhandene Integrationstest wurde parametrisiert,
um beide ungültigen Kombinationen explizit zu prüfen.

Beide Testfälle wurden erfolgreich ausgeführt.
Es wurden keine ungültigen Transaktionen gespeichert.

Zusätzlich wurde anhand vorhandener Unit- und
Integrationstests bestätigt, dass Einnahmenkategorien
nicht für Kategorie-Budgets verwendet werden können.

## 7. Gesamtbewertung

| Kennzahl | Anzahl |
|---|---:|
| Akzeptanzkriterien | 67 |
| Bestanden | 67 |
| Fehlgeschlagen | 0 |
| Blockiert | 0 |
| Offen | 0 |

Alle 67 definierten funktionalen Akzeptanzkriterien
wurden erfolgreich überprüft.

Davon wurden 65 Kriterien durch manuelle Prüfungen
und zwei Kriterien durch gezielte Integrationstests
nachgewiesen.

Während der Prüfung wurden zwei Verbesserungen der
Benutzeroberfläche identifiziert, umgesetzt und
anschließend erfolgreich überprüft:

- UI-V01: Monatsauswahl auf der Startseite
- UI-V02: Farbige Darstellung des Monatssaldos

Es wurden keine funktionalen Fehler festgestellt.

### Abschließender Regressionstest

- Geprüfter Quellcode: 6948c9d
- Konfiguration: Release
- Build: Erfolgreich
- Unit-Tests: 53 von 53 bestanden
- Integrationstests: 25 von 25 bestanden
- Automatisierte Tests insgesamt: 78 von 78 bestanden
- Fehlgeschlagene Tests: 0
- Übersprungene automatisierte Tests: 0
- Testausführungsdauer: 1,6 Sekunden

### Fazit

Die spezifizierten funktionalen Anforderungen
des vorgesehenen Funktionsumfangs wurden erfüllt.

Die funktionale Akzeptanzprüfung ist abgeschlossen.

Die systematische Prüfung der Qualitätsanforderungen,
die externe Beta-Testphase und die abschließende
Freigabe von Version 1.0 erfolgen separat.
