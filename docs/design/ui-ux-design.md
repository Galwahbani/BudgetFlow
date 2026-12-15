# UI/UX-Entwurf und visuelle Identität

> Dieses Dokument beschreibt die ursprüngliche akademische Basis bzw. den damaligen Entwurfsstand. Ergänzungen und die Abgrenzung des optionalen Online-Betabetriebs siehe [Evolutionsbericht (15.12.2026)](../evolution/beta-2026-12-15.md). Historische Anforderungen und Nachweise bleiben erhalten.

## 1. Zielsetzung

Die Benutzeroberfläche von BudgetFlow wurde im Rahmen
der Weiterentwicklung nach v0.3 grundlegend überarbeitet.

Ziel ist eine moderne, konsistente und verständliche
Darstellung persönlicher Finanzdaten. Die Bedienung soll
sowohl auf Desktop-Computern als auch auf mobilen
Endgeräten möglich sein.

Die Überarbeitung konzentriert sich auf die Präsentationsschicht.
Die bestehende Softwarearchitektur, Fachlogik und
Datenbankstruktur bleiben erhalten.

## 2. Visuelle Identität

Die visuelle Identität basiert auf dem Gestaltungskonzept
Ocean Blue.

![BudgetFlow-Logo](../../src/BudgetFlow.Web/wwwroot/images/brand/budgetflow-icon.svg)

Das Logo kombiniert drei aufsteigende Balken mit
einer aufwärtsgerichteten Linie. Es visualisiert finanzielle
Entwicklung und Übersichtlichkeit.

Der Leitspruch lautet:

> Deine Finanzen. Dein Flow.

### Farbpalette

| Farbe | Hexadezimalwert | Verwendung |
|---|---|---|
| Navy | #182844 | Navigation und Markenidentität |
| Primary Blue | #3769C6 | Primäre Aktionen und Hervorhebungen |
| Secondary Blue | #6696E8 | Ergänzende Akzente |
| Light Blue | #9BC9FA | Symbole und Akzente im dunklen Modus |
| Background | #F1F5FB | Heller Seitenhintergrund |
| Surface | #FFFFFF | Karten und Eingabefelder |
| Income | #12805D | Einnahmen und positive Zustände |
| Expense | #B83E52 | Ausgaben und negative Zustände |
| Warning | #946200 | Budgetwarnungen |

Im dunklen Modus werden Hintergrund-, Text- und
Statusfarben entsprechend angepasst.

### Typografie und Gestaltung

- Systemschriftarten ohne zusätzliche externe Abhängigkeiten.
- Einheitliche Abstände und abgerundete Oberflächen.
- Konsistente Karten, Formulare und Schaltflächen.
- Hervorhebung wichtiger Finanzbeträge durch Schriftgröße
  und Schriftgewicht.
- Zurückhaltende Animationen und Übergänge.

## 3. Navigation und Seitenstruktur

Die Anwendung verwendet eine einheitliche Seitennavigation
mit sechs Hauptbereichen.

| Bereich | Zweck |
|---|---|
| Übersicht | Finanzielle Situation des aktuellen Monats |
| Transaktionen | Erfassung, Verwaltung und Filterung |
| Kategorien | Verwaltung von Einnahmen- und Ausgabenkategorien |
| Budgets | Planung und Überwachung monatlicher Ausgabenlimits |
| Auswertungen | Monatliche und jährliche Finanzanalyse |
| Prognose | Schätzung der zukünftigen finanziellen Entwicklung |

Auf größeren Bildschirmen wird die Navigation als
dauerhaft sichtbare Seitenleiste dargestellt.

Auf kleineren Bildschirmen steht eine ein- und ausblendbare
Navigation zur Verfügung.

Die obere Leiste enthält den Umschalter für den
hellen und dunklen Darstellungsmodus sowie bei Bedarf
die mobile Navigation.

## 4. Interaktionskonzept

### Schaltflächen

| Aktion | Gestaltung |
|---|---|
| Erstellen | Umrandetes Plus-Symbol |
| Bearbeiten | Umrandetes Stift-Symbol |
| Löschen | Umrandetes Papierkorb-Symbol |
| Speichern | Primäre Schaltfläche mit Text |
| Filter anwenden | Primäre Schaltfläche mit Text |
| Abbrechen | Neutrale umrandete Schaltfläche |

Symbolbasierte Schaltflächen erhalten verständliche
Beschriftungen für assistive Technologien.

Zusätzliche Tooltips unterstützen die Bedienung mit
Maus und Tastatur.

Die Erstellung neuer Transaktionen erfolgt über
die Transaktionsseite. Formulare zur Erstellung von
Kategorien und Budgets können bei Bedarf eingeblendet werden.

### Datums- und Zahlenformate

- Datumsdarstellung im deutschen Format TT.MM.JJJJ.
- Manuelle Datumseingabe und native Kalenderauswahl.
- Monatsnamen in deutscher Sprache.
- Geldbeträge in Euro mit deutscher Zahlenformatierung.
- Erhalt eingegebener Datumswerte bei Validierungsfehlern.

Die Darstellung und das Öffnungs- beziehungsweise
Schließverhalten des nativen Kalenders können sich
zwischen Browsern unterscheiden.

## 5. Finanzvisualisierung

### Übersicht

Die Startseite stellt Einnahmen, Ausgaben und den
monatlichen Saldo dar.

Vergleichsbalken und ein Ringdiagramm visualisieren
die Verteilung der finanziellen Werte und Ausgabenkategorien.

### Budgets

Gesamtbudgets und Kategoriebudgets werden in Karten
mit Ausgabenlimit, tatsächlichen Ausgaben,
verbleibendem Betrag und prozentualer Auslastung dargestellt.

| Auslastung | Visueller Status |
|---|---|
| Unter 80 % | Im Budget |
| Ab 80 % und unter 100 % | Limit fast erreicht |
| Genau 100 % | Limit erreicht |
| Über 100 % | Überschritten |

Die Warnschwelle von 80 % dient ausschließlich
der visuellen Orientierung.

Die bestehende Geschäftsregel bleibt unverändert:
Ein Budget gilt erst bei Überschreitung seines Limits
als überschritten.

Gesamtbudgets und Kategoriebudgets werden unabhängig
voneinander betrachtet.

### Auswertungen

Die monatlichen und jährlichen Auswertungen unterstützen
weiterhin Tabellen- und Diagrammansichten.

Die Diagramme zeigen:

- Ausgaben nach Kategorie.
- Vergleich von Einnahmen und Ausgaben.
- Monatliche Saldoentwicklung bei Jahresauswertungen.

Interaktive Tooltips stellen ergänzende Beträge
und Prozentanteile bereit.

### Finanzprognose

Die Prognosezeiträume von 3, 6 und 12 Monaten
sind direkt auswählbar.

Historische Durchschnittswerte bilden weiterhin
die Grundlage der Prognose.

Gestrichelte Linien kennzeichnen prognostizierte Werte.
Die Berechnungsgrundlage und die Grenzen der Prognose
werden in der Benutzeroberfläche erläutert.

Der kumulierte Prognosesaldo stellt keinen
tatsächlichen Kontostand dar.

## 6. Heller und dunkler Darstellungsmodus

BudgetFlow unterstützt einen hellen und einen
dunklen Darstellungsmodus.

Die initiale Auswahl berücksichtigt die
Systemeinstellung des Benutzers.

Eine manuell gewählte Einstellung wird nach
Möglichkeit im lokalen Browserspeicher gespeichert.

Die Finanzdiagramme passen ihre Farben an den
aktiven Darstellungsmodus an.

## 7. Responsive Gestaltung und Zugänglichkeit

Die responsive Gestaltung basiert auf Bootstrap
und projektspezifischen CSS-Regeln.

Besondere Aufmerksamkeit gilt:

- Anpassung der Navigation an kleinere Bildschirme.
- Flexibler Anordnung von Karten und Formularen.
- Kompakter Darstellung der Transaktionsfilter.
- Horizontal scrollbaren Bereichen für breite Tabellen.
- Sichtbaren Fokuszuständen und Tastaturbedienung.
- Aussagekräftigen Beschriftungen interaktiver Elemente.
- Berücksichtigung reduzierter Bewegungseffekte.

Statische Tabellenzellen erhalten keine individuellen
Tabulatorstopps. Die Navigation konzentriert sich
auf interaktive Elemente und relevante Scrollbereiche.

## 8. Technische Umsetzung

Die Überarbeitung verwendet die bereits vorhandenen
Technologien:

- ASP.NET Core Razor Pages.
- Bootstrap.
- CSS und JavaScript.
- Lokal eingebundenes Chart.js.

Die gemeinsame Gestaltung wird in site.css definiert.
Die zentralen Layout-, Theme- und Tooltip-Funktionen
werden über das gemeinsame Layout und site.js bereitgestellt.

Separate JavaScript-Dateien unterstützen die
Datumsfelder und Finanzdiagramme.

Für die Überarbeitung wurden keine zusätzlichen
Frontend-Bibliotheken eingeführt.

Anpassungen der PageModels betreffen die Verarbeitung
von Datumswerten und die Auswahl des Budgetzeitraums.

## 9. Qualitätssicherung

### Manuelle Überprüfung

Alle sechs Hauptseiten wurden visuell überprüft.

Die responsive Darstellung wurde anhand
repräsentativer Desktop-, Tablet- und Smartphone-Größen
in Safari untersucht.

Festgestellte Probleme bei der mobilen Anordnung
der Transaktionsfilter wurden korrigiert.

Zusätzlich wurden die Datumsfelder, die Kalenderinteraktion,
Tooltips und die Tastaturnavigation überprüft.

Bei der Tastaturprüfung wurde festgestellt, dass
Safari abhängig von seinen Einstellungen bestimmte
Links bei der Tabulatornavigation überspringt.

Nach Aktivierung der vollständigen Tastaturnavigation
war die Navigation über Tab und Umschalt+Tab möglich.

### Automatisierte Regressionstests

Nach Abschluss der Überarbeitung wurde die Solution
in der Release-Konfiguration kompiliert.

| Prüfung | Ergebnis |
|---|---|
| Release-Build | Erfolgreich |
| Unit-Tests | 53 von 53 erfolgreich |
| Integrationstests | 24 von 24 erfolgreich |
| Gesamtergebnis | 77 von 77 erfolgreich |
| Fehlgeschlagene Tests | 0 |
| Übersprungene Tests | 0 |
| Git-Diff-Prüfung | Keine Whitespace-Fehler |

Die automatisierten Tests prüfen die bestehende
Fachlogik, die Anwendungsservices und die Persistenz.

Sie ersetzen keine automatisierten Browser- oder
Benutzeroberflächentests.

### Abgrenzung

Die manuellen Prüfungen stellen keine vollständige
WCAG-Konformitätsprüfung dar.

Zum Abschluss des ursprünglichen UI/UX-Redesigns
bestand folgender weiterer Prüfbedarf:

Die systematischen Akzeptanztests, die abschließende
Prüfung der Qualitätsanforderungen und die externe
Benutzerevaluation erfolgen in den nächsten Projektphasen.

## 10. Nachverfolgbarkeit

Die Überarbeitung wird über GitHub Issue #45
nachverfolgt.

Sie erweitert die bestehende Benutzeroberfläche,
ohne den vereinbarten funktionalen Umfang
oder die Facharchitektur grundlegend zu verändern.

## Ergänzungen aus der Akzeptanzprüfung

Während der systematischen Akzeptanzprüfung wurden
zwei Verbesserungen der Startseite identifiziert,
implementiert und überprüft.

### UI-V01 – Monatsauswahl

Die Startseite zeigt standardmäßig den aktuellen
Kalendermonat an.

Andere Monate können durch eine Monats- und Jahresauswahl
oder über Navigationsschaltflächen ausgewählt werden.
Die Schaltfläche „Aktueller Monat“ ermöglicht die
Rückkehr zur Standardeinstellung.

Alle Finanzwerte und Diagramme beziehen sich auf
den ausgewählten Monat.

Die responsive Darstellung wurde zusätzlich bei
390 und 320 Pixeln überprüft.

### UI-V02 – Farbige Saldodarstellung

Der Monatssaldo wird entsprechend seinem Wert
farblich gekennzeichnet:

| Zustand | Farbe |
|---|---|
| Positiver Saldo | Grün |
| Ausgeglichener Saldo | Gelb |
| Negativer Saldo | Rot |

Die numerische Darstellung bleibt unabhängig
von der Farbe erhalten.

Die Darstellung wurde im hellen und dunklen
Darstellungsmodus erfolgreich überprüft.

### Prüfergebnis

Beide Verbesserungen wurden erfolgreich überprüft.
Alle 67 funktionalen Akzeptanzkriterien und alle
78 automatisierten Testfälle wurden bestanden.

Weitere Nachweise:
[Systematische Akzeptanztests](../testing/acceptance-tests.md).

Die abschließende Prüfung der Qualitätsanforderungen
und die externe Beta-Testphase stehen noch aus.

## Ergänzung V8: Registrierung und Anmeldung

Im optionalen Online-Modus werden Serverfehler am jeweiligen Feld angezeigt und über `aria-describedby`, `aria-invalid` und `aria-live` zugeordnet. Fehler werden farblich und textlich gekennzeichnet. JavaScript fokussiert die erste fehlerhafte Eingabe und scrollt sie in den sichtbaren Bereich; Passwortregeln und Bestätigung werden laufend geprüft. Der Benutzername bleibt bei Fehlern erhalten; Passwörter und Einladungscode werden nach Serverablehnung nicht erneut ausgegeben. Die Anmeldemaske hält Fehler bei falschen Zugangsdaten absichtlich generisch. Die Benutzeroberfläche ist DE/EN/AR lokalisiert. Nachweis und Grenzen: [EV-09 / V8](../evolution/beta-2026-12-15.md#7-nachtrag-v8--authentifizierungsvalidierung).
