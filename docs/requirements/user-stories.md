# User Stories und Akzeptanzkriterien

> Dieses Dokument beschreibt die ursprüngliche akademische Basis bzw. den damaligen Entwurfsstand. Ergänzungen und die Abgrenzung des optionalen Online-Betabetriebs siehe [Evolutionsbericht (15.12.2026)](../evolution/beta-2026-12-15.md). Historische Anforderungen und Nachweise bleiben erhalten.

## 1. Ziel und Methodik

Die User Stories beschreiben die Anforderungen an BudgetFlow
aus der Perspektive des privaten Nutzers (ROLE-01).

Die Formulierung orientiert sich an Kapitel 2 des Kursbuchs:

> Als [Rolle] möchte ich [Funktion], damit [Nutzen].

Die Akzeptanzkriterien konkretisieren die erwartete
Funktionalität anhand überprüfbarer Bedingungen.

Sie werden nach dem Schema Gegeben – Wenn – Dann
formuliert und bilden die Grundlage für die späteren
Akzeptanztests.

Alle Beispiele verwenden fiktive Finanzdaten.
Die Ausgangsdaten gelten jeweils unabhängig
für das betreffende Akzeptanzkriterium.

## 2. EP-01 – Transaktionsverwaltung

### US-01 – Einnahmen erfassen

- Anforderung: REQ-01
- Use Case: UC-01
- Priorität: Must

Als privater Nutzer möchte ich meine Einnahmen erfassen,
damit ich einen Überblick über meine finanziellen
Zuflüsse erhalte.

#### Akzeptanzkriterien

**AC-01-01 – Gültige Einnahme**

- Gegeben: Die Einnahmenkategorie Gehalt existiert.
- Wenn: Der Nutzer eine Einnahme von 2.500,00 EUR
  am 01.11.2026 mit dieser Kategorie erfasst.
- Dann: Die Einnahme wird gespeichert und angezeigt.

**AC-01-02 – Ungültiger Betrag**

- Gegeben: Das Formular zur Einnahmenerfassung ist geöffnet.
- Wenn: Der Nutzer einen Betrag von 0,00 EUR,
  -10,00 EUR oder 10,123 EUR eingibt und speichern möchte.
- Dann: Die Eingabe wird jeweils abgelehnt,
  eine Fehlermeldung angezeigt und keine Einnahme gespeichert.

**AC-01-03 – Falscher Kategorietyp**

- Gegeben: Lebensmittel ist eine Ausgabenkategorie.
- Wenn: Der Nutzer versucht, eine Einnahme dieser
  Kategorie zuzuordnen.
- Dann: Die Zuordnung wird verhindert und die
  ungültige Einnahme wird nicht gespeichert.

**AC-01-04 – Optionale Beschreibung**

- Gegeben: Betrag, Datum und Einnahmenkategorie sind gültig.
- Wenn: Der Nutzer keine Beschreibung eingibt.
- Dann: Die Einnahme kann trotzdem gespeichert werden.

**AC-01-05 – Fehlende Pflichtangabe**

- Gegeben: Das Formular zur Einnahmenerfassung ist geöffnet.
- Wenn: Betrag, Datum oder Kategorie fehlt.
- Dann: Die Einnahme wird nicht gespeichert.
  Das System weist auf die fehlende Pflichtangabe hin.

### US-02 – Ausgaben erfassen

- Anforderung: REQ-02
- Use Case: UC-01
- Priorität: Must

Als privater Nutzer möchte ich meine Ausgaben erfassen,
damit ich nachvollziehen kann, wofür ich mein Geld ausgebe.

#### Akzeptanzkriterien

**AC-02-01 – Gültige Ausgabe**

- Gegeben: Die Ausgabenkategorie Lebensmittel existiert.
- Wenn: Der Nutzer eine Ausgabe von 25,50 EUR
  am 15.11.2026 erfasst und dieser Kategorie zuordnet.
- Dann: Die Ausgabe wird gespeichert und angezeigt.

**AC-02-02 – Ungültiger Betrag**

- Gegeben: Das Formular zur Ausgabenerfassung ist geöffnet.
- Wenn: Der Nutzer einen Betrag von 0,00 EUR,
  -5,00 EUR oder 5,123 EUR eingibt und speichern möchte.
- Dann: Die Eingabe wird jeweils abgelehnt,
  eine Fehlermeldung angezeigt und keine Ausgabe gespeichert.

**AC-02-03 – Falscher Kategorietyp**

- Gegeben: Gehalt ist eine Einnahmenkategorie.
- Wenn: Der Nutzer versucht, eine Ausgabe
  dieser Kategorie zuzuordnen.
- Dann: Die Zuordnung wird verhindert und die
  ungültige Ausgabe wird nicht gespeichert.

**AC-02-04 – Abbruch**

- Gegeben: Der Nutzer hat das Erfassungsformular geöffnet.
- Wenn: Er den Vorgang vor dem Speichern abbricht.
- Dann: Es wird keine Transaktion gespeichert.

**AC-02-05 – Optionale Beschreibung**

- Gegeben: Betrag, Datum und Ausgabenkategorie sind gültig.
- Wenn: Der Nutzer keine Beschreibung eingibt.
- Dann: Die Ausgabe kann trotzdem gespeichert werden.

**AC-02-06 – Fehlende Pflichtangabe**

- Gegeben: Das Formular zur Ausgabenerfassung ist geöffnet.
- Wenn: Betrag, Datum oder Kategorie fehlt.
- Dann: Die Ausgabe wird nicht gespeichert.
  Das System weist auf die fehlende Pflichtangabe hin.

### US-03 – Transaktionen bearbeiten

- Anforderung: REQ-03
- Use Case: UC-02
- Priorität: Must

Als privater Nutzer möchte ich vorhandene Transaktionen
bearbeiten, damit ich fehlerhafte Eingaben korrigieren kann.

#### Akzeptanzkriterien

**AC-03-01 – Gültige Bearbeitung**

- Gegeben: Eine Ausgabe über 25,50 EUR existiert.
- Wenn: Der Nutzer den Betrag auf 30,00 EUR ändert
  und die Änderung speichert.
- Dann: Die vorhandene Ausgabe enthält den neuen Betrag.
  Es wird keine zusätzliche Transaktion erstellt.

**AC-03-02 – Weitere bearbeitbare Angaben**

- Gegeben: Eine Ausgabe ist gespeichert.
- Wenn: Der Nutzer ein gültiges Datum, eine andere
  Ausgabenkategorie und eine Beschreibung speichert.
- Dann: Die geänderten Angaben werden übernommen.

**AC-03-03 – Ungültige Bearbeitung**

- Gegeben: Eine Ausgabe über 25,50 EUR existiert.
- Wenn: Der Nutzer den Betrag auf -5,00 EUR ändern möchte.
- Dann: Das System lehnt die Änderung ab.
  Der ursprüngliche Betrag bleibt erhalten.

**AC-03-04 – Unveränderlicher Transaktionstyp**

- Gegeben: Eine gespeicherte Ausgabe existiert.
- Wenn: Der Nutzer die Transaktion bearbeitet.
- Dann: Der Transaktionstyp kann nicht von Ausgabe
  zu Einnahme geändert werden.

**AC-03-05 – Aktualisierung der Auswertungen**

- Gegeben: Eine Ausgabe von 25,50 EUR ist in der
  Monatsübersicht und einem Kategorie-Budget enthalten.
- Wenn: Der Nutzer den Betrag auf 30,00 EUR erhöht.
- Dann: Beim nächsten Aufruf berücksichtigen
  Finanzübersicht und Budgetstatus den geänderten Betrag.

### US-04 – Transaktionen löschen

- Anforderung: REQ-04
- Use Case: UC-03
- Priorität: Must

Als privater Nutzer möchte ich nicht benötigte
Transaktionen löschen, damit meine Finanzdaten korrekt bleiben.

#### Akzeptanzkriterien

**AC-04-01 – Bestätigte Löschung**

- Gegeben: Eine Ausgabe über 30,00 EUR existiert.
- Wenn: Der Nutzer die Löschung anfordert und bestätigt.
- Dann: Die Transaktion wird gelöscht und ist
  nicht mehr in der Transaktionsliste enthalten.

**AC-04-02 – Abgebrochene Löschung**

- Gegeben: Eine gespeicherte Transaktion existiert.
- Wenn: Der Nutzer die Löschung anfordert, aber abbricht.
- Dann: Die Transaktion bleibt unverändert erhalten.

**AC-04-03 – Aktualisierung der Auswertungen**

- Gegeben: Im November existiert genau eine Ausgabe
  über 30,00 EUR und ein Gesamtbudget von 100,00 EUR.
- Wenn: Der Nutzer die Ausgabe löscht.
- Dann: Beim nächsten Aufruf beträgt die Ausgabensumme
  0,00 EUR und das verbleibende Budget 100,00 EUR.

### US-09 – Transaktionen filtern

- Anforderung: REQ-09
- Use Case: UC-04
- Priorität: Should

Als privater Nutzer möchte ich meine Transaktionen
filtern, damit ich bestimmte Buchungen gezielt finden kann.

#### Akzeptanzkriterien

**AC-09-01 – Zeitraumfilter**

- Gegeben: Transaktionen vom 31.10., 01.11.,
  30.11. und 01.12.2026 existieren.
- Wenn: Der Nutzer den Zeitraum vom 01.11.2026
  bis zum 30.11.2026 auswählt.
- Dann: Ausschließlich die Transaktionen vom
  01.11. und 30.11.2026 werden angezeigt.

**AC-09-02 – Kombinierte Filter**

- Gegeben: Einnahmen und Ausgaben verschiedener
  Kategorien sind gespeichert.
- Wenn: Der Nutzer November 2026, den Typ Ausgabe
  und die Kategorie Lebensmittel auswählt.
- Dann: Nur Transaktionen, die alle drei Bedingungen
  erfüllen, werden angezeigt.

**AC-09-03 – Keine passenden Transaktionen**

- Gegeben: Für den gewählten Filter existieren
  keine passenden Transaktionen.
- Wenn: Der Nutzer den Filter anwendet.
- Dann: Das System zeigt einen entsprechenden Hinweis.

### US-13 – Transaktionen anzeigen

- Anforderung: REQ-15
- Use Case: UC-04
- Priorität: Must

Als privater Nutzer möchte ich meine gespeicherten
Transaktionen einsehen, damit ich meine Buchungen
nachvollziehen kann.

#### Akzeptanzkriterien

**AC-13-01 – Vollständige Darstellung**

- Gegeben: Mehrere Einnahmen und Ausgaben sind gespeichert.
- Wenn: Der Nutzer die Transaktionsübersicht öffnet.
- Dann: Datum, Typ, Betrag, Kategorie und vorhandene
  Beschreibung jeder Transaktion werden angezeigt.

**AC-13-02 – Sortierung**

- Gegeben: Transaktionen vom 01.11., 10.11.
  und 20.11.2026 sind gespeichert.
- Wenn: Der Nutzer die Transaktionsliste öffnet.
- Dann: Die Transaktionen werden in der Reihenfolge
  20.11., 10.11. und 01.11.2026 angezeigt.

**AC-13-03 – Leere Transaktionsliste**

- Gegeben: Es sind keine Transaktionen gespeichert.
- Wenn: Der Nutzer die Transaktionsübersicht öffnet.
- Dann: Das System zeigt einen entsprechenden Hinweis.

## 3. EP-02 – Kategorienverwaltung

### US-05 – Kategorien verwalten

- Anforderung: REQ-05
- Use Case: UC-05
- Priorität: Must

Als privater Nutzer möchte ich meine Transaktionen
vordefinierten und eigenen Kategorien zuordnen,
damit ich meine Finanzen sinnvoll strukturieren kann.

#### Akzeptanzkriterien

**AC-05-01 – Vordefinierte Kategorien**

- Gegeben: BudgetFlow wird erstmalig gestartet.
- Wenn: Der Nutzer die Kategorienverwaltung öffnet.
- Dann: Alle in REQ-05 definierten Einnahmen-
  und Ausgabenkategorien sind vorhanden.

**AC-05-02 – Eigene Kategorie anlegen**

- Gegeben: Die Ausgabenkategorie Kleidung existiert nicht.
- Wenn: Der Nutzer Kleidung als eigene Ausgabenkategorie anlegt.
- Dann: Die Kategorie wird gespeichert und steht
  bei der Ausgabenerfassung zur Auswahl.

**AC-05-03 – Doppelte Kategorien**

- Gegeben: Die Ausgabenkategorie Lebensmittel existiert.
- Wenn: Der Nutzer eine weitere Ausgabenkategorie
  mit dem Namen " lebensmittel " anlegen möchte.
- Dann: Das System lehnt die Eingabe wegen
  des bereits vorhandenen Kategorienamens ab.

**AC-05-04 – Eigene Kategorie umbenennen**

- Gegeben: Eine eigene Kategorie namens Kleidung existiert.
- Wenn: Der Nutzer sie in Bekleidung umbenennt.
- Dann: Der neue Name wird gespeichert und vorhandene
  Zuordnungen zu Transaktionen bleiben erhalten.

**AC-05-05 – Unbenutzte Kategorie löschen**

- Gegeben: Eine eigene Kategorie existiert, auf die
  weder Transaktionen noch Budgets verweisen.
- Wenn: Der Nutzer diese Kategorie löscht.
- Dann: Die Kategorie wird entfernt.

**AC-05-06 – Verwendete Kategorie löschen**

- Gegeben: Eine eigene Kategorie wird durch eine
  Transaktion oder ein Budget referenziert.
- Wenn: Der Nutzer die Kategorie löschen möchte.
- Dann: Das System lehnt die Löschung ab.
  Kategorie und Referenzen bleiben erhalten.

**AC-05-07 – Schutz vordefinierter Kategorien**

- Gegeben: Die vordefinierte Kategorie Lebensmittel existiert.
- Wenn: Der Nutzer sie umbenennen oder löschen möchte.
- Dann: Das System verhindert die Änderung.

**AC-05-08 – Leerer Kategoriename**

- Gegeben: Die Kategorienverwaltung ist geöffnet.
- Wenn: Der Nutzer einen leeren Namen oder einen
  ausschließlich aus Leerzeichen bestehenden Namen eingibt.
- Dann: Das System lehnt das Speichern ab.

## 4. EP-03 – Finanzübersicht

### US-06 – Monatliche Finanzübersicht

- Anforderung: REQ-06
- Use Case: UC-06
- Priorität: Must

Als privater Nutzer möchte ich meine monatlichen
Einnahmen, Ausgaben und den Saldo sehen,
damit ich meine finanzielle Situation beurteilen kann.

#### Akzeptanzkriterien

**AC-06-01 – Monatsberechnung**

- Gegeben: Im November 2026 sind Einnahmen von
  2.500,00 EUR und Ausgaben von 1.670,00 EUR gespeichert.
- Wenn: Der Nutzer November 2026 auswählt.
- Dann: Das System zeigt Einnahmen von 2.500,00 EUR,
  Ausgaben von 1.670,00 EUR und einen Saldo von 830,00 EUR.

**AC-06-02 – Zeitliche Abgrenzung**

- Gegeben: Eine Ausgabe von 50,00 EUR am 31.10.2026
  und eine Ausgabe von 100,00 EUR am 01.11.2026 existieren.
- Wenn: Der Nutzer November 2026 auswählt.
- Dann: Die monatliche Ausgabensumme beträgt 100,00 EUR.

**AC-06-03 – Monat ohne Transaktionen**

- Gegeben: Im ausgewählten Monat existieren keine Transaktionen.
- Wenn: Der Nutzer die Monatsübersicht öffnet.
- Dann: Einnahmen, Ausgaben und Saldo betragen 0,00 EUR.

**AC-06-04 – Negativer Saldo**

- Gegeben: Die Einnahmen betragen 500,00 EUR
  und die Ausgaben 650,00 EUR.
- Wenn: Der Nutzer den betreffenden Monat auswählt.
- Dann: Der Saldo beträgt -150,00 EUR.

### US-10 – Grafische Auswertung

- Anforderung: REQ-10
- Use Case: UC-06
- Priorität: Should

Als privater Nutzer möchte ich meine Finanzdaten
grafisch dargestellt sehen, damit ich Ausgabenverteilungen
und zeitliche Entwicklungen leichter erkennen kann.

#### Akzeptanzkriterien

**AC-10-01 – Monatliche Kategorienauswertung**

- Gegeben: Im November wurden 300,00 EUR für
  Lebensmittel und 900,00 EUR für Wohnen ausgegeben.
- Wenn: Der Nutzer die grafische Monatsauswertung öffnet.
- Dann: Die Kategorien werden mit den zugehörigen
  Ausgabensummen von 300,00 EUR und 900,00 EUR dargestellt.

**AC-10-02 – Jährlicher Vergleich**

- Gegeben: Im Januar betragen die Einnahmen 2.000,00 EUR
  und die Ausgaben 1.500,00 EUR.
  Im Februar betragen sie 2.200,00 EUR und 1.700,00 EUR.
  In den übrigen Monaten existieren keine Transaktionen.
- Wenn: Der Nutzer die grafische Jahresauswertung öffnet.
- Dann: Die monatlichen Einnahmen und Ausgaben werden
  für das ausgewählte Jahr korrekt vergleichend dargestellt.

### US-11 – Jährliche Finanzübersicht

- Anforderung: REQ-13
- Use Case: UC-06
- Priorität: Must

Als privater Nutzer möchte ich eine Jahresübersicht erhalten,
damit ich meine finanzielle Entwicklung über ein
vollständiges Kalenderjahr beurteilen kann.

#### Akzeptanzkriterien

**AC-11-01 – Jahresberechnung**

- Gegeben: Im Jahr 2026 wurden Einnahmen von
  30.000,00 EUR und Ausgaben von 24.000,00 EUR erfasst.
- Wenn: Der Nutzer das Jahr 2026 auswählt.
- Dann: Das System zeigt Einnahmen von 30.000,00 EUR,
  Ausgaben von 24.000,00 EUR und einen Saldo von 6.000,00 EUR.

**AC-11-02 – Jahresgrenzen**

- Gegeben: Ausgaben über 100,00 EUR am 31.12.2025,
  200,00 EUR am 01.01.2026, 300,00 EUR am 31.12.2026
  und 400,00 EUR am 01.01.2027 sind gespeichert.
- Wenn: Der Nutzer das Jahr 2026 auswählt.
- Dann: Die jährliche Ausgabensumme beträgt 500,00 EUR.

**AC-11-03 – Jahr ohne Transaktionen**

- Gegeben: Für das ausgewählte Jahr existieren keine Transaktionen.
- Wenn: Der Nutzer die Jahresübersicht öffnet.
- Dann: Einnahmen, Ausgaben und Saldo betragen 0,00 EUR.

### US-14 – Finanzprognose

- Anforderung: REQ-16
- Use Case: UC-09
- Priorität: Could

Als privater Nutzer möchte ich eine Prognose meiner
zukünftigen Einnahmen, Ausgaben und Salden erhalten,
damit ich meine Haushaltsplanung besser vorbereiten kann.

#### Akzeptanzkriterien

**AC-14-01 – Positive Prognose**

- Gegeben: In den letzten drei abgeschlossenen Monaten
  betragen die Einnahmen durchschnittlich 4.100,00 EUR
  und die Ausgaben 2.700,00 EUR.
- Wenn: Der Nutzer sechs Prognosemonate auswählt.
- Dann: Der monatliche Saldo beträgt 1.400,00 EUR
  und der kumulierte Prognosesaldo 8.400,00 EUR.

**AC-14-02 – Negativer und ausgeglichener Saldo**

- Gegeben: Die durchschnittlichen Ausgaben übersteigen
  die Einnahmen oder entsprechen diesen genau.
- Wenn: Der Nutzer eine Prognose öffnet.
- Dann: Das System zeigt einen negativen beziehungsweise
  ausgeglichenen Saldo an.

**AC-14-03 – Unzureichende Datengrundlage**

- Gegeben: Mindestens einer der drei historischen Monate
  enthält keine Transaktionen.
- Wenn: Der Nutzer eine Prognose anfordert.
- Dann: Das System zeigt einen verständlichen Hinweis
  und erstellt keine Prognose.

**AC-14-04 – Zeitliche Abgrenzung**

- Gegeben: Das Referenzdatum liegt im Dezember 2026.
- Wenn: Eine Prognose erstellt wird.
- Dann: Ausschließlich September, Oktober und November
  2026 werden berücksichtigt. Die Prognose beginnt
  im Januar 2027.

**AC-14-05 – Prognosezeitraum**

- Gegeben: Eine ausreichende Datengrundlage liegt vor.
- Wenn: Der Nutzer 3, 6 oder 12 Monate auswählt.
- Dann: Die entsprechende Anzahl von Prognosemonaten
  wird angezeigt und der kumulierte Saldo korrekt berechnet.
- Und: Andere Prognosezeiträume werden abgelehnt.

**AC-14-06 – Darstellung und Transparenz**

- Gegeben: Eine Prognose wurde berechnet.
- Wenn: Der Nutzer die Ergebnisse betrachtet.
- Dann: Die Ergebnisse werden tabellarisch und grafisch
  dargestellt. Die Berechnungsgrundlage und die
  Unsicherheit der Schätzung werden erläutert.
- Und: Gespeicherte Transaktionen bleiben unverändert.

## 5. EP-04 – Budgetverwaltung

### US-07 – Monatliche Kategorie-Budgets

- Anforderung: REQ-07
- Use Case: UC-07
- Priorität: Must

Als privater Nutzer möchte ich monatliche Budgets
für einzelne Ausgabenkategorien festlegen,
damit ich meine Ausgaben gezielt planen kann.

#### Akzeptanzkriterien

**AC-07-01 – Kategorie-Budget anlegen**

- Gegeben: Die Ausgabenkategorie Lebensmittel existiert.
- Wenn: Der Nutzer für November 2026 ein Budget
  von 400,00 EUR festlegt.
- Dann: Das Budget wird für diese Kategorie und
  diesen Monat gespeichert.

**AC-07-02 – Doppeltes Budget**

- Gegeben: Für Lebensmittel existiert bereits ein
  Budget im November 2026.
- Wenn: Der Nutzer ein weiteres Budget für dieselbe
  Kategorie und denselben Monat anlegen möchte.
- Dann: Das System lehnt das Anlegen eines zweiten
  Budgets ab und weist auf das vorhandene Budget hin.

**AC-07-03 – Budget bearbeiten**

- Gegeben: Ein Lebensmittelbudget von 400,00 EUR existiert.
- Wenn: Der Nutzer es auf 450,00 EUR ändert.
- Dann: Die vorhandene Budgetgrenze beträgt 450,00 EUR.

**AC-07-04 – Budget löschen**

- Gegeben: Ein Kategorie-Budget und zugehörige
  Ausgaben existieren.
- Wenn: Der Nutzer das Budget löscht.
- Dann: Das Budget wird entfernt.
  Die Ausgaben bleiben erhalten.

**AC-07-05 – Ungültiges Kategorie-Budget**

- Gegeben: Der Nutzer möchte ein Kategorie-Budget anlegen.
- Wenn: Er eine Einnahmenkategorie oder einen
  nicht positiven Betrag verwenden möchte.
- Dann: Das System verhindert das Speichern.

**AC-07-06 – Unabhängige Kalendermonate**

- Gegeben: Für Lebensmittel besteht im November 2026
  ein Budget von 400,00 EUR.
- Wenn: Der Nutzer für Dezember 2026 ein Budget
  von 500,00 EUR für dieselbe Kategorie anlegt.
- Dann: Beide Budgets bleiben unabhängig gespeichert.

### US-08 – Budgetstatus prüfen

- Anforderung: REQ-08
- Use Case: UC-08
- Priorität: Must

Als privater Nutzer möchte ich meine tatsächlichen
Ausgaben mit meinen Budgetgrenzen vergleichen,
damit ich Budgetüberschreitungen frühzeitig erkenne.

#### Akzeptanzkriterien

**AC-08-01 – Budget nicht ausgeschöpft**

- Gegeben: Das Lebensmittelbudget beträgt 400,00 EUR
  und die zugehörigen Ausgaben betragen 300,00 EUR.
- Wenn: Der Nutzer den Budgetstatus aufruft.
- Dann: Budgetgrenze, Ausgaben und ein verbleibender
  Betrag von 100,00 EUR werden angezeigt.

**AC-08-02 – Budgetgrenze erreicht**

- Gegeben: Das Budget beträgt 400,00 EUR
  und die Ausgaben betragen genau 400,00 EUR.
- Wenn: Der Nutzer den Budgetstatus aufruft.
- Dann: Der verbleibende Betrag beträgt 0,00 EUR.
  Es liegt keine Budgetüberschreitung vor.

**AC-08-03 – Budget überschritten**

- Gegeben: Das Budget beträgt 400,00 EUR
  und die Ausgaben betragen 420,00 EUR.
- Wenn: Der Nutzer den Budgetstatus aufruft.
- Dann: Der verbleibende Betrag beträgt -20,00 EUR.
  Die Überschreitung wird sichtbar gekennzeichnet.

**AC-08-04 – Kein Budget vorhanden**

- Gegeben: Für den ausgewählten Monat existiert kein Budget.
- Wenn: Der Nutzer die Budgetübersicht öffnet.
- Dann: Das System zeigt einen entsprechenden Hinweis
  und keine Budgetüberschreitung an.

**AC-08-05 – Unabhängige Budgetauswertung**

- Gegeben: Das Gesamtbudget beträgt 1.800,00 EUR.
  Das Lebensmittelbudget beträgt 400,00 EUR.
  Die Lebensmittelausgaben betragen 420,00 EUR
  und die übrigen Ausgaben 1.250,00 EUR.
- Wenn: Der Nutzer den Budgetstatus aufruft.
- Dann: Das verbleibende Gesamtbudget beträgt 130,00 EUR.
  Das verbleibende Lebensmittelbudget beträgt -20,00 EUR.
  Nur das Lebensmittelbudget ist überschritten.

**AC-08-06 – Einnahmen beeinflussen das Budget nicht**

- Gegeben: Ein Gesamtbudget von 500,00 EUR,
  Ausgaben von 200,00 EUR und Einnahmen von 1.000,00 EUR
  sind für denselben Monat gespeichert.
- Wenn: Der Nutzer den Budgetstatus aufruft.
- Dann: Das verbleibende Budget beträgt 300,00 EUR.

**AC-08-07 – Nur eine Budgetart vorhanden**

- Gegeben: Ein Gesamtbudget oder ein Kategorie-Budget
  existiert, jedoch nicht beide Budgetarten.
- Wenn: Der Nutzer die Budgetübersicht öffnet.
- Dann: Das vorhandene Budget wird korrekt ausgewertet.

**AC-08-08 – Budget ohne Ausgaben**

- Gegeben: Ein Kategorie-Budget von 400,00 EUR existiert,
  aber keine Ausgaben für diese Kategorie im gewählten Monat.
- Wenn: Der Nutzer den Budgetstatus aufruft.
- Dann: Die Ausgaben betragen 0,00 EUR und das
  verbleibende Budget beträgt 400,00 EUR.

### US-12 – Monatliches Gesamtbudget

- Anforderung: REQ-14
- Use Case: UC-07
- Priorität: Must

Als privater Nutzer möchte ich ein monatliches
Gesamtbudget festlegen, damit ich meine gesamten
monatlichen Ausgaben kontrollieren kann.

#### Akzeptanzkriterien

**AC-12-01 – Gesamtbudget anlegen**

- Gegeben: Für November 2026 existiert kein Gesamtbudget.
- Wenn: Der Nutzer ein Gesamtbudget von 1.800,00 EUR anlegt.
- Dann: Das Budget wird für diesen Monat gespeichert.

**AC-12-02 – Doppeltes Gesamtbudget**

- Gegeben: Für November 2026 existiert bereits ein Gesamtbudget.
- Wenn: Der Nutzer ein weiteres Gesamtbudget
  für November anlegen möchte.
- Dann: Das System verhindert das Anlegen eines zweiten
  Gesamtbudgets für denselben Monat.

**AC-12-03 – Gesamtbudget bearbeiten**

- Gegeben: Ein Gesamtbudget von 1.800,00 EUR existiert.
- Wenn: Der Nutzer es auf 2.000,00 EUR ändert.
- Dann: Das vorhandene Gesamtbudget beträgt 2.000,00 EUR.

**AC-12-04 – Gesamtbudget löschen**

- Gegeben: Ein Gesamtbudget, Kategorie-Budgets
  und Transaktionen existieren.
- Wenn: Der Nutzer das Gesamtbudget löscht.
- Dann: Ausschließlich das Gesamtbudget wird entfernt.
  Kategorie-Budgets und Transaktionen bleiben erhalten.

**AC-12-05 – Ungültige Budgetgrenze**

- Gegeben: Der Nutzer möchte ein Gesamtbudget anlegen.
- Wenn: Er 0,00 EUR, -100,00 EUR oder 100,123 EUR eingibt.
- Dann: Das System lehnt die Eingabe jeweils ab
  und speichert kein Budget.

## 6. Anforderungszuordnung

| User Story | Anforderung | Use Case | Priorität |
|---|---|---|---|
| US-01 | REQ-01 | UC-01 | Must |
| US-02 | REQ-02 | UC-01 | Must |
| US-03 | REQ-03 | UC-02 | Must |
| US-04 | REQ-04 | UC-03 | Must |
| US-05 | REQ-05 | UC-05 | Must |
| US-06 | REQ-06 | UC-06 | Must |
| US-07 | REQ-07 | UC-07 | Must |
| US-08 | REQ-08 | UC-08 | Must |
| US-09 | REQ-09 | UC-04 | Should |
| US-10 | REQ-10 | UC-06 | Should |
| US-11 | REQ-13 | UC-06 | Must |
| US-12 | REQ-14 | UC-07 | Must |
| US-13 | REQ-15 | UC-04 | Must |
| US-14 | REQ-16 | UC-09 | Could |

REQ-11 und REQ-12 werden für v1.0 nicht umgesetzt.
Daher werden keine User Stories für diese Erweiterungen
in den aktuellen Funktionsumfang aufgenommen.

## 7. Methodische Grundlage

Kursbuch: Software Engineering – An Introduction to
Key Activities, Processes, and Tools.

Kapitel 2: Requirements Engineering.

- Natural language – User Stories
- Epics, Stories and Detailed Requirements (Abbildung 2.6)

Die Akzeptanzkriterien werden ergänzend in Anlehnung
an das Given-When-Then-Schema formuliert.
