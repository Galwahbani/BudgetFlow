# Prüfbericht für BudgetFlow 1.0 · RC3

**16.–17.12.2026 · macOS 27.3 · Apple M2 · 8 GiB · .NET SDK 10.0.405**

Der lokale Release-Build meldete **0 Warnungen und 0 Fehler**. Die automatisierten Prüfungen verwendeten isolierte Instanzen und fiktive Daten. Das Projekt wurde ohne frühere Build-Ausgaben aus lokal verfügbaren NuGet-Paketen in ein leeres Paketverzeichnis wiederhergestellt. Die externe NuGet-Prüfung war bei diesem Offline-Lauf deaktiviert. Die Prüfung des Zielcommits in [GitHub Actions](https://github.com/Galwahbani/BudgetFlow/actions/workflows/ci.yml) ist davon getrennt.

## 1. REQ-08 · Was passiert beim letzten Cent?

Bei einem Limit von 1.000 € zeigte RC2 für drei verschiedene Zustände 100,0 % an. Der [neue Browserfall](../../tests/browser/budget_boundary.py) scheiterte auf RC2 schon beim ersten Vergleich. Er erwartete 99,999 % und erhielt 100,0 %. In RC3 gelten für ein Gesamtbudget und ein gleich hohes Kategorienlimit folgende Werte.

| Ausgaben | Anzeige in beiden Ansichten | Verbleibend | Status | Balkenwert |
|---:|---:|---:|---|---:|
| 999,99 € | 99,999 % | 0,01 € | Limit fast erreicht | 99,999 |
| 1.000,00 € | 100,0 % | 0,00 € | Limit erreicht | 100 |
| 1.000,01 € | 100,001 % | −0,01 € | Überschritten | 100 |

Die Anzeige verwendet normalerweise eine Nachkommastelle. Würde das Runden fälschlich genau 0, 80 oder 100 % ergeben, erhöht [BudgetStatusDto](../../src/BudgetFlow.Application/Models.cs) die Genauigkeit, bis die Abweichung sichtbar ist. Der Warnstatus richtet sich nach den tatsächlichen Beträgen. Der Balken endet bei 100 %. Der Text für Hilfstechnologien benennt die volle Auslastung einschließlich einer Überschreitung. [MoneyDisplay](../../src/BudgetFlow.Web/MoneyDisplay.cs) berücksichtigt die gewählte Sprache.

Die [zwölf neuen Unit-Fälle](../../tests/BudgetFlow.UnitTests/BudgetUtilizationTests.cs) behandeln unter anderem die 80-Prozent-Schwelle und einen Cent unter und über dem Höchstlimit von 1 Mio. €. Bei 999.999,99 € Ausgaben lautet der Wert 99,999999 %. Eine zusätzliche Chromium-Prüfung bei 320, 390, 768 und 1.440 Pixeln ergab in beiden Ansichten keinen horizontalen Seitenüberlauf.

## 2. Automatisierte Regression

| Projekt | Bestanden | Fehlgeschlagen | Übersprungen | Abgedeckte Zeilen | Verzweigungen |
|---|---:|---:|---:|---:|---:|
| Unit · Domain und Application | 132 | 0 | 0 | 400 / 1.210 · 33,06 % | 168 / 396 · 42,42 % |
| Integration · zusätzlich Infrastructure | 96 | 0 | 0 | 3.521 / 3.707 · 94,98 % | 314 / 448 · 70,09 % |

[228 Einzelergebnisse aus zwei TRX-Dateien](nachweise/Testergebnisse_RC3.tsv). Ohne die Dateien unter `Migrations/` erfasste der Integrationslauf 1.400 von 1.557 Zeilen (89,92 %). Die neue Anzeigelogik wird direkt im Unit-Projekt und über die Oberfläche geprüft. Die Werte der getrennten Coverlet-Läufe überlappen sich. Web, Razor und JavaScript liegen außerhalb der Messung.

Die [Browserregression](nachweise/Regression_RC3.tsv) lief mit Python 3.14.3 und Playwright 1.66.0. Das [Testprogramm](../../tests/browser/run_all.py) prüfte die Versionen Chromium 160.0.8195.19, Google Chrome 158.0.8127.109, Playwright Firefox 162.0 und Playwright WebKit 27.2. Alle vier Läufe bestanden. Jeder Lauf umfasst Buchungen, Sparplanung, Auswertungen und Übersicht in beiden Betriebsarten sowie Export, Kontotrennung und Löschung im lokal gestarteten Online-Modus.

- Für die Übersicht wurden je Browser 36 Kombinationen aus zwei Betriebsarten, drei Sprachen, zwei Farbschemata und drei Breiten geprüft, insgesamt 144.
- Zusätzlich prüfte der Budgetfall die drei Centpositionen in Deutsch, Englisch und Arabisch in beiden Betriebsarten. Bei 390 Pixeln wurden Gesamt- und Kategorienbudget, Beschriftungen, Balken und zugängliche Prozentwerte verglichen.
- Die [27 automatisierten Abläufe für UC-01 bis UC-09](nachweise/Browser_RC3.tsv) bestanden in Chrome, Playwright Firefox und Playwright WebKit. Die für NFR-07 vorgesehene manuelle Wiederholung im installierten Safari, Chrome und Firefox bleibt offen. Der [Prüfplan in Abschnitt 4 des RC2-Berichts](rc2.md) beschreibt die Schritte.

## 3. NFR-01 · Vollständige lokale HTTPS-Antworten

Das [Messprogramm](../../tests/performance/nfr01.py) erzeugte 200 Einnahmen, 800 Ausgaben und fünf Budgets. Jede Ansicht erhielt eine Aufwärmanfrage und zehn sequenzielle Messungen. Die Zeiten umfassen den Verbindungsaufbau bis zum letzten Byte. Status und Inhalt wurden geprüft.

| Ansicht | Aufwärmen (ms) | Minimum (ms) | Mittelwert (ms) | Maximum (ms) |
|---|---:|---:|---:|---:|
| Transaktionen | 361,313 | 45,814 | 53,994 | 62,131 |
| Monat | 100,048 | 19,204 | 21,511 | 27,388 |
| Jahr | 36,606 | 21,431 | 22,847 | 26,974 |
| Budgets | 51,228 | 17,146 | 18,073 | 19,879 |

Alle [40 Messungen](nachweise/Performance_RC3.tsv) blieben unter 2.000 ms. Die Werte gelten für Einzelzugriffe auf diesem Rechner. Die Darstellung im Browser und parallele Last wurden dabei nicht gemessen.

## 4. Wechsel von V9 und Wiederherstellung mit Testdaten

Für die [Migrationsprobe](../../tests/browser/rehearse_upgrade.py) wurden V9 aus `bba022766af55de65bc80ce687dba86d4242f264` und der RC3-Prüfstand getrennt veröffentlicht. Zwei fiktive Konten erhielten je eine eigene Ausgabe und ein Gesamtbudget. Die Anwendung wurde für die Testkopie der Daten angehalten.

1. Beim ersten Start von RC3 migrierte die Kontodatenbank. Die Warteschlange für Löschaufträge war leer.
2. Nach der ersten Anmeldung war genau eine Finanzdatenbank aktualisiert, nach der zweiten waren es beide. Jede hatte neun neue Prüftrigger.
3. Beide Konten konnten sich auch nach einem Neustart von RC3 anmelden. Zuordnungen, Geldwerte und Trennung blieben erhalten.
4. Eine separate Instanz von V9 startete mit der ursprünglichen Testkopie. Anmeldung und Werte stimmten. Integritäts- und Fremdschlüsselprüfungen verliefen in allen drei Datenbanken erfolgreich.

Diese lokale Probe nutzt eine synthetische Momentaufnahme. Sie belegt keine Wiederherstellung einer verschlüsselten Produktivsicherung. Änderungen oder Löschungen nach einer Sicherung müssten bei einer tatsächlichen Wiederherstellung gesondert berücksichtigt werden.

## 5. Wiederholung

Die [Voraussetzungen und Testbefehle in Abschnitt 5](rc2.md) gelten auch für RC3. Die Browserregression enthält den neuen Budgetfall. Für eine zusätzliche Wiederholung der Migrationsprobe sind zwei frische Ausgabeverzeichnisse erforderlich. Im Projektstamm mit verfügbarer Git-Historie und eingerichteter Python-Umgebung ausführen.

```bash
set -e
work="$(mktemp -d)"
mkdir "$work/v9"
git archive bba022766af55de65bc80ce687dba86d4242f264 src global.json | tar -xf - -C "$work/v9"
dotnet publish "$work/v9/src/BudgetFlow.Web" -c Release -o "$work/alt"
dotnet publish src/BudgetFlow.Web -c Release -o "$work/neu"
python3 -B tests/browser/rehearse_upgrade.py "$work/alt" "$work/neu"
```

[Änderungen](../../CHANGELOG.md) · [Zuordnung der Prüffälle](../traceability.md) · [Arbeitsteilung](../ki-nutzung.md)
