# Lokale Prüfung von BudgetFlow v1.0-rc2

**16.12.2026 · macOS 27.3 (26C62) · Apple M2 · 8 GiB · .NET SDK 10.0.405**

Der Release-Build und alle **216 .NET-Testfälle** bestanden. Die vier Browserläufe waren erfolgreich. Alle 40 Messungen blieben unter zwei Sekunden. Für die manuelle Abnahme nach NFR-07 steht die Wiederholung im installierten Safari, Chrome und Firefox aus.

Codex führte die Prüfungen lokal auf temporären Kopien mit fiktiven Daten aus. Die Dateien unter `src` und die zwei .NET-Testprojekte sind gegenüber RC1 bytegleich. Die Bezeichnung RC2 kennzeichnet hier den Prüfumfang des lokalen Projekts. [Versionszuordnung und Freigabe](../planning/release-plan.md) · [Änderungen](../../CHANGELOG.md)

## 1. Build, fachliche Prüfungen und Abdeckung

Der Build begann ohne alte Build-Ausgaben und mit einem leeren Paketverzeichnis. NuGet verwendete die lokal verfügbaren Pakete. Die Online-Prüfung auf Paketwarnungen war für diesen Offline-Lauf deaktiviert. Der erfolgreiche Build lief mit einem MSBuild-Prozess und meldete **0 Warnungen und 0 Fehler**. Die Installation aus dem öffentlichen Paketfeed wurde dabei nicht geprüft.

| Testprojekt | Bestanden | Fehlgeschlagen | Übersprungen | Zeilen | Verzweigungen |
|---|---:|---:|---:|---:|---:|
| Unit · Domain und Application | 120 | 0 | 0 | 390 / 1.200 · 32,50 % | 154 / 380 · 40,53 % |
| Integration · zusätzlich Infrastructure | 96 | 0 | 0 | 3.521 / 3.697 · 95,24 % | 314 / 432 · 72,69 % |

Die [216 Einzelergebnisse](nachweise/Testergebnisse_RC2.tsv) stammen aus zwei TRX-Dateien. Die Tabelle enthält die Methoden und Laufzeiten ohne Rechnernamen oder Parameterwerte. Eine parametrisierte Methode kann mehrfach vorkommen.

Coverlet 6.0.4 erfasste je Projekt unterschiedliche Teile des Codes. Ohne Dateien unter `Migrations/` ergeben sich für die Integration **1.400 von 1.547 Zeilen (90,50 %)**. Dafür wurden die Zeilen je Klasse im Cobertura-Bericht gezählt und nur Zeilen mit mindestens einem Treffer als abgedeckt gewertet. Web, Razor und JavaScript liegen außerhalb der Messung. Die Werte der beiden Projekte überlappen sich und lassen sich nicht zu einer Gesamtquote addieren.

Die [zwei Gegenproben](gegenproben.md) prüfen ergänzend, ob ausgewählte Tests eine vertauschte Reihenfolge und einen fehlenden Budgethinweis erkennen. Die absichtlich geänderte Kopie ist von der Ergebnistabelle getrennt.

## 2. NFR-01 · Antwortzeit bei 1.000 Buchungen

Das [Messskript](../../tests/performance/nfr01.py) erzeugt eine leere lokale Datenbank und verteilt 200 Einnahmen und 800 Ausgaben auf fünf Kategorien und zwölf Monate. Für Dezember 2026 kommen ein Gesamtbudget und vier Kategorienlimits hinzu. Vor der Messung prüft das Skript Datenbankintegrität, Fremdschlüssel und Datensatzanzahl.

Auf dem lokalen Release-Build erfolgte für jede Ansicht zuerst eine Aufwärmanfrage. Danach folgten zehn sequenzielle Runden mit je einer Anfrage pro Ansicht. Die Zeit umfasst jeweils eine neue TCP- und TLS-Verbindung bis zum letzten Byte der Antwort. Das Skript kontrolliert zusätzlich Status, vollständiges HTML und den erwarteten Inhalt, etwa alle 1.000 Buchungskennungen der Liste. Für die Grenze von 2.000 ms zählt jede einzelne Messung.

| Ansicht | Aufwärmen (ms) | Minimum (ms) | Mittelwert (ms) | Maximum (ms) | Bestanden |
|---|---:|---:|---:|---:|---:|
| Transaktionen | 438,343 | 50,397 | 59,536 | 69,354 | 10 / 10 |
| Monat | 103,923 | 21,961 | 24,334 | 28,135 | 10 / 10 |
| Jahr | 32,720 | 23,430 | 26,491 | 32,890 | 10 / 10 |
| Budgets | 60,131 | 19,245 | 20,603 | 23,219 | 10 / 10 |

[Einzelmessungen und Antwortgrößen](nachweise/Performance_RC2.tsv) · [Qualitätsanforderungen](../requirements/quality-requirements.md)

Die Transaktionsliste umfasste 4.458.637 Byte. Selbst eine kurze Antwortzeit auf dem eigenen Rechner sagt wenig darüber aus, wie schnell ein Mobilgerät diese Liste lädt und zeichnet. Weitere Ressourcen, Darstellung, Netzlaufzeiten zu einem entfernten Server und parallele Nutzer lagen außerhalb des Versuchs.

## 3. Browserregression in zwei Betriebsarten

[Playwright 1.66.0 und Python 3.14.3](../../tests/browser/run_all.py) prüften temporär gestartete HTTPS-Instanzen auf der Loopback-Adresse. Für den Online-Modus entstanden ausschließlich fiktive Konten in der jeweiligen Testkopie. Der Produktivserver blieb unberührt.

| Ziel | Gemeldete Version | Lokaler Betrieb | Online-Modus auf dem Testrechner | Layouts |
|---|---|---|---|---:|
| Chromium | 160.0.8195.19 | Bestanden | Bestanden | 36 / 36 |
| Installiertes Google Chrome | 158.0.8127.109 | Bestanden | Bestanden | 36 / 36 |
| Playwright Firefox | 162.0 | Bestanden | Bestanden | 36 / 36 |
| Playwright WebKit | 27.2 | Bestanden | Bestanden | 36 / 36 |

Die [Laufübersicht](nachweise/Regression_RC2.tsv) ordnet die Ausgaben des Testprogramms dem jeweiligen Browser zu. Pro Browser wurden dieselben 36 Kombinationen aus zwei Betriebsarten, drei Sprachen, zwei Farbschemata und drei Breiten (320, 390 und 1.440 Pixel) ausgeführt. Damit ergeben sich 144 Layoutprüfungen.

- [Buchungen und Datumsgrenzen](../../tests/browser/transactions.py) decken Januar 0001 und Dezember 9999, Filter, Bearbeitung und bestätigtes Löschen ab. Der lokale Durchlauf dieser Gruppe deaktiviert JavaScript.
- [Sparplanung und Berichte](../../tests/browser/savings_reports.py) prüfen unter anderem 999,99 € von 1.000 €, den letzten Cent, Fehler bei der Simulation und die Unterscheidung zwischen null und fehlenden Monatsdaten.
- [Übersicht](../../tests/browser/dashboard.py) prüft Nachträge, Diagrammposition, Bedienung über die Tastatur, Sichtschutz im Tab, Leserichtung und Anzeigebreiten.
- [Konten](../../tests/browser/account.py) prüft die Trennung von Exporten und Profilbildern, die Löschbestätigung und die erneute Registrierung mit demselben Namen.

## 4. NFR-07 · Was ist noch offen?

Der [zusätzliche Test](../../tests/browser/compatibility.py) bildet für jeden der [neun Use Cases](../requirements/use-cases.md) einen konkreten Ablauf im lokalen Betrieb ab. Alle **27 automatisierten Abläufe** in Chrome, Playwright Firefox und Playwright WebKit bestanden. Die [Ergebnistabelle](nachweise/Browser_RC2.tsv) nennt für jeden Fall den beobachteten Prüfpunkt. Die 27 Abläufe und die Layoutprüfungen sind getrennte Versuche.

Die Anforderung sieht eine manuelle Prüfung mit den drei installierten stabilen Browsern unter macOS vor. Safari 27.3 ließ ohne aktivierte Fernsteuerung keine WebDriver-Sitzung zu. Die Einstellung blieb unverändert. WebKit ist ein ergänzender Test der Browser-Engine. Auch bei gleicher Versionsnummer ist der Playwright-Build von Firefox von der installierten Ausgabe zu unterscheiden. Die [frühere manuelle Abnahme](quality-tests.md) bleibt historisch.

Für eine Wiederholung in jedem installierten Browser mit jeweils leerer lokaler Datenbank gelten folgende Prüfpunkte. Browser, Version, Prüfdatum, Ergebnis und Abweichungen sind dabei pro Durchlauf festzuhalten.

| Use Case | Eingabe oder Aktion | Erwartete Beobachtung |
|---|---|---|
| UC-01 | Im laufenden Monat 250 € Einnahme und 25 € Ausgabe „Bahnfahrt“ anlegen | Beide Buchungen sichtbar |
| UC-02 | Fahrt auf 30,50 € ändern | Aktualisierter Betrag in der Liste |
| UC-03 | Zusätzliche Ausgabe „Storno“ über 5 € anlegen und Löschung bestätigen | Die zwei ersten Buchungen bleiben erhalten |
| UC-04 | „Bahnfahrt“ suchen | Genau ein Treffer |
| UC-05 | Ausgabenkategorie „RC Testfahrten“ anlegen | Im Buchungsformular auswählbar |
| UC-06 | Monatstabelle öffnen | 30,50 € Ausgaben und 219,50 € Saldo |
| UC-07 | Gesamtbudget 25 € speichern und Seite neu laden | Grenze bleibt erhalten |
| UC-08 | Budgetstatus ablesen | Überschreitung um 5,50 € |
| UC-09 | Prognose ohne Vormonate aufrufen, dann je 100 € Einnahme in den drei abgeschlossenen Vormonaten eintragen und drei Prognosemonate wählen | Zuerst Hinweis auf fehlende Daten, danach 300 € Gesamtsaldo |

## 5. Prüfläufe reproduzieren

Im Projektordner sind .NET 10, Python mit Playwright, die zugehörigen Browser, Google Chrome und OpenSSL erforderlich. Für die unten gezeigten Browserläufe müssen die jeweiligen Playwright-Browser bereits verfügbar sein. Die Befehle verwenden ein neues temporäres Ausgabeverzeichnis für die veröffentlichte Testanwendung.

```bash
dotnet restore BudgetFlow.slnx
dotnet build BudgetFlow.slnx -c Release --no-restore
dotnet test BudgetFlow.slnx -c Release --no-build --logger trx --collect "XPlat Code Coverage"
publish_dir="$(mktemp -d)"
dotnet publish src/BudgetFlow.Web -c Release --no-build -o "$publish_dir"
python3 -B tests/performance/nfr01.py "$publish_dir"
python3 -B tests/browser/compatibility.py "$publish_dir" chrome firefox webkit
for browser in chromium chrome firefox webkit
do
    python3 -B tests/browser/run_all.py --browser "$browser" || break
done
```

Der [Workflow](../../.github/workflows/ci.yml) prüft Restore, Build und .NET-Tests unter Ubuntu. Für diese lokale Fassung wurde kein GitHub-Lauf ausgelöst. Die Browserläufe, Gegenproben und Messungen sind eigene lokale Prüfungen. Die manuelle Abnahme aller 67 Kriterien, eine erneute externe Befragung, ein Produktivtest und eine vollständige Rücksicherung waren nicht Teil dieses Laufs.
