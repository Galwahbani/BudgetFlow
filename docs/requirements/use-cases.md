# Use Cases – BudgetFlow

> Dieses Dokument beschreibt die ursprüngliche akademische Basis bzw. den damaligen Entwurfsstand. Ergänzungen und die Abgrenzung des optionalen Online-Betabetriebs siehe [Evolutionsbericht (15.12.2026)](../evolution/beta-2026-12-15.md). Historische Anforderungen und Nachweise bleiben erhalten.

## 1. Einführung

Die Anwendungsfälle beschreiben die Interaktion zwischen
dem privaten Nutzer und BudgetFlow aus fachlicher Sicht.

Die Modellierung orientiert sich an Kapitel 2 des
Kursbuchs, insbesondere an Abbildung 2.8 und Tabelle 2.2.

## 2. Use-Case-Diagramm

![Use-Case-Diagramm von BudgetFlow](use-case-diagram.svg)

[Bearbeitbare PlantUML-Quelle](use-case-diagram.puml)

## 3. Akteure

| ID | Akteur | Beschreibung |
|---|---|---|
| ROLE-01 | Privater Nutzer | Verwaltet persönliche Einnahmen, Ausgaben, Kategorien und Budgets. |

## 4. Use-Case-Beschreibungen

### UC-01 – Transaktion erfassen

| Attribut | Beschreibung |
|---|---|
| Use-Case-ID | UC-01 |
| Name | Transaktion erfassen |
| Priorität | Must |
| Akteure | Privater Nutzer |
| Beschreibung | Erfassung einer Einnahme oder Ausgabe. |
| Auslöser | Der Nutzer möchte eine neue Transaktion erfassen. |
| Vorbedingungen | Die Anwendung ist gestartet. Eine passende Kategorie ist vorhanden. |
| Nachbedingungen | Die gültige Transaktion ist gespeichert und in der Transaktionsliste sichtbar. |
| Anforderungen | REQ-01, REQ-02 |
| Geschäftsregeln | BR-01, BR-02, BR-07, BR-08 |

#### Standardszenario

1. Der Nutzer wählt die Funktion zur Transaktionserfassung.
2. Das System stellt die Eingabemöglichkeiten bereit.
3. Der Nutzer wählt eine Kategorie. Ihr Typ legt fest,
   ob die Buchung eine Einnahme oder eine Ausgabe ist.
4. Der Nutzer gibt Betrag und Datum ein und ergänzt
   optional eine Beschreibung.
5. Der Nutzer bestätigt die Eingaben.
6. Das System prüft die Eingaben.
7. Das System speichert die Transaktion.
8. Das System zeigt die gespeicherte Transaktion
   in der Transaktionsliste an.

#### Alternativszenarien

- 5a: Der Nutzer bricht die Erfassung ab.
  Es wird keine Transaktion gespeichert.
- 6a: Der Betrag ist ungültig.
  Das System zeigt eine Fehlermeldung.
  Fortsetzung bei Schritt 4.
- 6b: Eine Pflichtangabe fehlt oder die Kategorie
  ist ungültig. Das System zeigt eine Fehlermeldung.
  Fortsetzung bei Schritt 3.

### UC-02 – Transaktion bearbeiten

| Attribut | Beschreibung |
|---|---|
| Use-Case-ID | UC-02 |
| Name | Transaktion bearbeiten |
| Priorität | Must |
| Akteure | Privater Nutzer |
| Beschreibung | Korrektur einer bestehenden Transaktion. |
| Auslöser | Der Nutzer möchte eine gespeicherte Transaktion ändern. |
| Vorbedingungen | Die ausgewählte Transaktion existiert. |
| Nachbedingungen | Die gültigen Änderungen sind gespeichert. |
| Anforderungen | REQ-03 |
| Geschäftsregeln | BR-01, BR-02, BR-07, BR-08 |

#### Standardszenario

1. Der Nutzer wählt eine vorhandene Transaktion aus.
2. Das System zeigt die gespeicherten Daten an.
3. Der Nutzer ändert Betrag, Datum oder Beschreibung.
   Für einen Kategoriewechsel wählt er eine andere
   Kategorie desselben Typs.
4. Der Nutzer bestätigt die Änderungen.
5. Das System prüft die geänderten Daten.
6. Das System speichert die Änderungen.
7. Das System zeigt die aktualisierte Transaktion an.

#### Alternativszenarien

- 4a: Der Nutzer bricht die Bearbeitung ab.
  Die ursprünglichen Daten bleiben erhalten.
- 5a: Mindestens eine Eingabe ist ungültig.
  Das System zeigt eine Fehlermeldung.
  Fortsetzung bei Schritt 3.

Der [TransactionService](../../src/BudgetFlow.Application/TransactionService.cs)
prüft auch bei direkter Übermittlung, ob der Kategorietyp
zur ursprünglichen Buchung passt. Bei einem Typwechsel
lehnt er die Änderung ab.

### UC-03 – Transaktion löschen

| Attribut | Beschreibung |
|---|---|
| Use-Case-ID | UC-03 |
| Name | Transaktion löschen |
| Priorität | Must |
| Akteure | Privater Nutzer |
| Beschreibung | Entfernen einer bestehenden Transaktion. |
| Auslöser | Der Nutzer möchte eine Transaktion löschen. |
| Vorbedingungen | Die ausgewählte Transaktion existiert. |
| Nachbedingungen | Die bestätigte Transaktion ist gelöscht. |
| Anforderungen | REQ-04 |
| Geschäftsregeln | BR-08 |

#### Standardszenario

1. Der Nutzer wählt eine vorhandene Transaktion aus.
2. Der Nutzer fordert die Löschung an.
3. Das System fordert eine Bestätigung an.
4. Der Nutzer bestätigt die Löschung.
5. Das System löscht die Transaktion.
6. Das System zeigt die aktualisierte Transaktionsliste an.

#### Alternativszenarien

- 4a: Der Nutzer lehnt die Bestätigung ab.
  Das System beendet den Löschvorgang.
  Die Transaktion bleibt erhalten.

### UC-04 – Transaktionen anzeigen und filtern

| Attribut | Beschreibung |
|---|---|
| Use-Case-ID | UC-04 |
| Name | Transaktionen anzeigen und filtern |
| Priorität | Must (Anzeige), Should (Filter) |
| Akteure | Privater Nutzer |
| Beschreibung | Anzeige und gezieltes Auffinden von Transaktionen. |
| Auslöser | Der Nutzer öffnet die Transaktionsübersicht. |
| Vorbedingungen | Die Anwendung ist gestartet. |
| Nachbedingungen | Die Transaktionen werden entsprechend der Auswahl angezeigt. |
| Anforderungen | REQ-09, REQ-15 |
| Geschäftsregeln | BR-07 |

#### Standardszenario

1. Der Nutzer öffnet die Transaktionsübersicht.
2. Das System ermittelt die gespeicherten Transaktionen.
3. Das System zeigt Datum, Typ, Betrag, Kategorie
   und vorhandene Beschreibung an.
4. Die Transaktionen werden nach Datum absteigend
   angezeigt.

#### Alternativszenarien

- 2a: Es sind keine Transaktionen vorhanden.
  Das System zeigt einen entsprechenden Hinweis.
- 4a (Should): Der Nutzer wählt einen Zeitraum,
  Transaktionstyp oder eine Kategorie als Filter aus.
  Das System zeigt nur passende Transaktionen an.
  Mehrere aktive Filter werden gemeinsam berücksichtigt.
  Start- und Enddatum sind eingeschlossen.
- 4b (Should): Keine Transaktion erfüllt die Filterbedingungen.
  Das System zeigt einen entsprechenden Hinweis.

### UC-05 – Kategorien verwalten

| Attribut | Beschreibung |
|---|---|
| Use-Case-ID | UC-05 |
| Name | Kategorien verwalten |
| Priorität | Must |
| Akteure | Privater Nutzer |
| Beschreibung | Anlegen, Umbenennen und Löschen eigener Kategorien. |
| Auslöser | Der Nutzer öffnet die Kategorienverwaltung. |
| Vorbedingungen | Die Anwendung ist gestartet. |
| Nachbedingungen | Die bestätigte gültige Kategorieänderung ist gespeichert. |
| Anforderungen | REQ-05 |
| Geschäftsregeln | BR-02, BR-03 |

#### Standardszenario

1. Der Nutzer öffnet die Kategorienverwaltung.
2. Das System zeigt die vorhandenen Kategorien an.
3. Der Nutzer wählt die Funktion zum Anlegen
   einer Kategorie.
4. Der Nutzer gibt einen Namen ein und wählt
   den Typ Einnahme oder Ausgabe.
5. Der Nutzer bestätigt seine Eingaben.
6. Das System prüft den Namen auf Gültigkeit
   und Eindeutigkeit innerhalb des gewählten Typs.
7. Das System speichert die Kategorie.
8. Das System zeigt die aktualisierte Kategorienliste an.

#### Alternativszenarien

- 3a: Der Nutzer wählt eine eigene Kategorie zum
  Umbenennen und gibt einen neuen Namen ein.
  Fortsetzung bei Schritt 5. Der Typ bleibt unverändert.
- 3b: Der Nutzer möchte eine eigene Kategorie löschen.
  Das System prüft bestehende Referenzen.
  Bestehen keine Referenzen, wird die Kategorie gelöscht.
  Fortsetzung bei Schritt 8.
- 3c: Der Nutzer möchte eine vordefinierte Kategorie
  umbenennen oder löschen.
  Das System lässt die Änderung nicht zu.
- 3d: Die zu löschende Kategorie wird noch durch
  Transaktionen oder Budgets referenziert.
  Das System lehnt die Löschung ab und weist auf
  den Grund hin.
- 5a: Der Nutzer bricht den Vorgang ab.
  Es werden keine Änderungen gespeichert.
- 6a: Der Kategoriename ist leer oder bereits vergeben.
  Das System zeigt eine Fehlermeldung.
  Fortsetzung bei der Eingabe des Namens.

Die vordefinierten Kategorien werden bei der erstmaligen
Nutzung gemäß REQ-05 bereitgestellt.

### UC-06 – Finanzübersicht anzeigen

| Attribut | Beschreibung |
|---|---|
| Use-Case-ID | UC-06 |
| Name | Finanzübersicht anzeigen |
| Priorität | Must (Summen und Salden), Should (Diagramme) |
| Akteure | Privater Nutzer |
| Beschreibung | Darstellung der finanziellen Situation für einen Monat oder ein Jahr. |
| Auslöser | Der Nutzer öffnet die Finanzübersicht. |
| Vorbedingungen | Die Anwendung ist gestartet. |
| Nachbedingungen | Die Finanzwerte des ausgewählten Zeitraums werden angezeigt. |
| Anforderungen | REQ-06, REQ-10, REQ-13 |
| Geschäftsregeln | BR-04, BR-07, BR-08 |

#### Standardszenario

1. Der Nutzer öffnet die Finanzübersicht.
2. Der Nutzer wählt einen Kalendermonat oder
   ein Kalenderjahr.
3. Das System ermittelt die relevanten Transaktionen.
4. Das System berechnet die Summe der Einnahmen.
5. Das System berechnet die Summe der Ausgaben.
6. Das System berechnet den Saldo.
7. Das System zeigt die berechneten Werte an.

#### Alternativszenarien

- 3a: Im ausgewählten Zeitraum sind keine
  Transaktionen vorhanden.
  Einnahmen, Ausgaben und Saldo betragen 0,00 EUR.
  Fortsetzung bei Schritt 7.
- 7a (Should): Bei einer Monatsübersicht stellt
  das System die Ausgaben nach Kategorien grafisch dar.
- 7b (Should): Bei einer Jahresübersicht stellt
  das System die monatlichen Einnahmen und Ausgaben
  vergleichend dar.

**Präzisierung für v1.0-rc1.** Schritt 3a betrifft die Summen
des ausgewählten Zeitraums. Im Monatsvergleich innerhalb eines
Jahres kennzeichnet die Tabelle Monate ohne Buchungen mit
„Keine Buchungsdaten“. Das Diagramm lässt dort eine Lücke.
Bei gleich hohen Einnahmen und Ausgaben ist der Saldo
des erfassten Monats 0,00 EUR. [Prüffälle](../traceability.md)

### UC-07 – Budgets verwalten

| Attribut | Beschreibung |
|---|---|
| Use-Case-ID | UC-07 |
| Name | Budgets verwalten |
| Priorität | Must |
| Akteure | Privater Nutzer |
| Beschreibung | Festlegen, Ändern und Löschen monatlicher Budgets. |
| Auslöser | Der Nutzer möchte eine Budgetgrenze verwalten. |
| Vorbedingungen | Die Anwendung ist gestartet. |
| Nachbedingungen | Die bestätigte gültige Budgetänderung ist gespeichert. |
| Anforderungen | REQ-07, REQ-14 |
| Geschäftsregeln | BR-01, BR-06, BR-07 |

#### Standardszenario

1. Der Nutzer öffnet die Budgetverwaltung.
2. Der Nutzer wählt einen Kalendermonat.
3. Der Nutzer wählt ein Gesamtbudget oder
   ein Kategorie-Budget.
4. Bei einem Kategorie-Budget wählt der Nutzer
   eine Ausgabenkategorie.
5. Der Nutzer gibt die gewünschte Budgetgrenze ein.
6. Der Nutzer bestätigt die Eingaben.
7. Das System prüft die Gültigkeit der Daten
   und die Eindeutigkeit des Budgets.
8. Das System speichert das Budget.
9. Das System zeigt das gespeicherte Budget an.

#### Alternativszenarien

- 3a: Der Nutzer wählt ein bestehendes Budget
  zum Bearbeiten.
  Fortsetzung bei Schritt 5.
- 3b: Der Nutzer wählt ein bestehendes Budget
  zum Löschen.
  Das System löscht das Budget und zeigt die
  aktualisierte Budgetliste an.
  Die Transaktionen bleiben erhalten.
- 6a: Der Nutzer bricht den Vorgang ab.
  Es werden keine Änderungen gespeichert.
- 7a: Die Budgetgrenze ist ungültig.
  Das System zeigt eine Fehlermeldung.
  Fortsetzung bei Schritt 5.
- 7b: Für den gewählten Monat besteht bereits
  ein Gesamtbudget bzw. ein Budget für die
  ausgewählte Kategorie.
  Das System weist auf das bestehende Budget hin.
  Der Nutzer kann dieses bearbeiten.
- 7c: Die gewählte Kategorie ist keine gültige
  Ausgabenkategorie.
  Das System lehnt die Eingabe ab.
  Fortsetzung bei Schritt 4.

### UC-08 – Budgetstatus prüfen

| Attribut | Beschreibung |
|---|---|
| Use-Case-ID | UC-08 |
| Name | Budgetstatus prüfen |
| Priorität | Must |
| Akteure | Privater Nutzer |
| Beschreibung | Vergleich tatsächlicher Ausgaben mit festgelegten Budgetgrenzen. |
| Auslöser | Der Nutzer öffnet die Budgetübersicht. |
| Vorbedingungen | Die Anwendung ist gestartet. |
| Nachbedingungen | Der Status der vorhandenen Budgets wird angezeigt. |
| Anforderungen | REQ-08 |
| Geschäftsregeln | BR-05, BR-06, BR-07, BR-08 |

#### Standardszenario

1. Der Nutzer öffnet die Budgetübersicht.
2. Der Nutzer wählt einen Kalendermonat.
3. Das System ermittelt die vorhandenen Budgets.
4. Das System berechnet für jedes Budget die
   relevanten tatsächlichen Ausgaben.
5. Das System berechnet das verbleibende Budget.
6. Das System zeigt Budgetgrenze, tatsächliche
   Ausgaben und verbleibenden Betrag an.
7. Das System kennzeichnet vorhandene
   Budgetüberschreitungen.

#### Alternativszenarien

- 3a: Für den Monat ist kein Budget vorhanden.
  Das System zeigt einen entsprechenden Hinweis.
  Es wird keine Budgetüberschreitung angezeigt.
- 3b: Es existiert nur ein Gesamtbudget oder
  es existieren nur Kategorie-Budgets.
  Die vorhandenen Budgets werden ausgewertet.
  Fehlende Budgets verhindern diese Auswertung nicht.
- 4a: Für ein vorhandenes Budget liegen keine
  Ausgaben vor. Die tatsächlichen Ausgaben
  betragen 0,00 EUR.
  Fortsetzung bei Schritt 5.
- 5a: Das verbleibende Budget beträgt genau 0,00 EUR.
  Die Budgetgrenze ist erreicht, aber nicht überschritten.
  Fortsetzung bei Schritt 6.
- 5b: Das verbleibende Budget ist negativ.
  Die Budgetüberschreitung wird in Schritt 7
  sichtbar gekennzeichnet.

Gesamtbudget und Kategorie-Budgets werden unabhängig
voneinander ausgewertet.

### UC-09 – Finanzprognose anzeigen

| Attribut | Beschreibung |
|---|---|
| Use-Case-ID | UC-09 |
| Name | Finanzprognose anzeigen |
| Priorität | Could |
| Akteure | Privater Nutzer |
| Beschreibung | Rechnerische Schätzung der zukünftigen finanziellen Entwicklung. |
| Auslöser | Der Nutzer öffnet die Finanzprognose. |
| Vorbedingungen | Die Anwendung ist gestartet. |
| Nachbedingungen | Eine Prognose oder ein Hinweis auf fehlende Daten wird angezeigt. |
| Anforderungen | REQ-16 |
| Geschäftsregeln | BR-09 |

#### Standardszenario

1. Der Nutzer öffnet die Finanzprognose.
2. Der Nutzer wählt 3, 6 oder 12 Prognosemonate.
3. Das System ermittelt die Transaktionen der letzten
   drei abgeschlossenen Kalendermonate.
4. Das System prüft die Datengrundlage.
5. Das System berechnet die durchschnittlichen Einnahmen
   und Ausgaben sowie die prognostizierten Salden.
6. Das System zeigt die Ergebnisse tabellarisch
   und grafisch an.
7. Das System erläutert die Berechnungsgrundlage
   und die Grenzen der Prognose.

#### Alternativszenarien

- 4a: Mindestens ein historischer Monat enthält keine
  Transaktionen. Das System zeigt einen Hinweis an.
  Eine Prognose wird nicht erstellt.
- 2a: Ein ungültiger Prognosezeitraum wird übergeben.
  Das System zeigt eine Fehlermeldung an.

## 5. Anforderungszuordnung

| Use Case | Funktionale Anforderungen |
|---|---|
| UC-01 | REQ-01, REQ-02 |
| UC-02 | REQ-03 |
| UC-03 | REQ-04 |
| UC-04 | REQ-09, REQ-15 |
| UC-05 | REQ-05 |
| UC-06 | REQ-06, REQ-10, REQ-13 |
| UC-07 | REQ-07, REQ-14 |
| UC-08 | REQ-08 |
| UC-09 | REQ-16 |

REQ-11 und REQ-12 sind nicht Bestandteil des
geplanten Funktionsumfangs von v1.0 und werden
deshalb nicht durch Use Cases modelliert.

## 6. Methodische Grundlage

Kursbuch: Software Engineering – An Introduction to
Key Activities, Processes, and Tools.

- Kapitel 2: Requirements Engineering
- Abbildung 2.8: Example Use Case Diagram
- Tabelle 2.2: Use Case Templates
