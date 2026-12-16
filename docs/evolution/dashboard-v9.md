# V9 – Übersicht, Transaktionen und Sichtschutz

Ausgangspunkt ist V8 (`48d29a0`). Dieser Nachtrag ergänzt die bisherige
[Evolution](beta-2026-12-15.md) und die [Traceability-Matrix](../traceability.md).
Die früheren Testergebnisse und die akademische Anforderungsbasis bleiben erhalten.

## EV-10 – Zuletzt erfasste Transaktionen

Unter Saldo, Einnahmen und Ausgaben stehen bis zu drei Einträge aus allen
Monaten. Eine nachträglich erfasste Buchung für den Vormonat erscheint zuerst.
Eine Bearbeitung verschiebt die Buchung nicht. Ohne Einträge erscheint ein
Hinweis. Die Karte öffnet die Transaktionsliste. Die separate Plus-Schaltfläche
öffnet über `mode=new` das vorhandene Formular mit derselben Validierung.

Der Seitenhandler ruft über `TransactionService` die Methode
`ITransactionRepository.ListRecentlyAddedAsync` auf. Die Abfrage nutzt den
bestehenden Datenbankkontext und begrenzt das Ergebnis in SQLite auf drei
Datensätze. Die automatisch vergebene ID dient als Näherung für die Reihenfolge
der Erfassung. Ein Erfassungszeitpunkt wird nicht gespeichert. Die reguläre
Transaktionsliste bleibt nach Buchungsdatum sortiert.

Auf die Karte folgt direkt der interaktive SVG-Saldoverlauf. Er, die Budgets
und das Chart.js-Ausgabendiagramm beziehen sich weiterhin auf den gewählten
Monat. Ein leerer Monat kann daher eine gefüllte Transaktionskarte haben.
Die Änderung benötigt keine Migration.

## EV-11 – Sichtschutz

Das Auge neben dem Monatssaldo schaltet den Sichtschutz per Klick, Eingabe-
oder Leertaste um. Vor dem ersten Betrag wird die Einstellung für den Tab
gelesen. Beträge, Einträge, Anteile, Balken, Warnungen, Diagramme und
zugehörige Tabellen sind bei aktivem Sichtschutz auch für assistive Technik
ausgeblendet. Monatswechsel, Navigation und Erfassung bleiben erreichbar.

Der Schlüssel `budgetflow-dashboard-private` in `sessionStorage` enthält bei
aktivem Sichtschutz nur den Wert `1`. Das Einblenden entfernt den Schlüssel.
Bei blockiertem Speicher gilt die Wahl nur für die aktuelle Seite. Die
Funktion reduziert das Risiko des Mitlesens. Finanzdaten bleiben im
Seitenquelltext und auf anderen Seiten verfügbar. Der Sichtschutz ersetzt
keine Zugangskontrolle. Die [Datenschutzprüfung](../datenschutz-interessenabwaegung.md)
zur Browserspeicherung bleibt offen.

## Prüfung

Im Projektstamm mit .NET 10, Python 3, Playwright, Chromium und OpenSSL:

    dotnet build BudgetFlow.slnx -c Release
    dotnet test BudgetFlow.slnx -c Release --no-build
    python3 tests/browser/dashboard.py

Der optionale Browserlauf veröffentlicht den zuvor erstellten Release-Build
temporär und startet pro Betriebsart eine eigene HTTPS-Instanz auf der
Loopback-Schnittstelle. Er nutzt fiktive Buchungen, ein temporäres Zertifikat
und im Online-Modus zwei synthetische Konten. Der Test benötigt keine
Produktionskonfiguration.

Lokales Ergebnis unter Debian 13 mit SDK 10.0.405 und Chromium 156:

- Release-Build ohne Fehler oder Warnungen. 109 Unit- und 81 Integrationstests
  bestanden, kein übersprungener Test.
- In beiden Betriebsarten bestanden die Prüfungen für Kartenreihenfolge,
  Direkteinstieg, Monatswechsel, Sichtschutz, blockierten Speicher, getrennte
  Tabs, Budgetwarnungen und Diagramme. Die Online-Prüfung bestätigte außerdem
  die Trennung der Transaktionskarten zweier Konten.
- 36 Layoutkombinationen bestanden: zwei Betriebsarten, Deutsch, Englisch und
  Arabisch mit RTL, helles und dunkles Design, 320, 390 und 1440 Pixel Breite.

Der Browserlauf ist von der .NET-CI getrennt. Er wiederholt weder die
vollständigen früheren Browserläufe noch die historischen Qualitätsmessungen.

## Freigabe

Die Änderung `a858982` wurde über [PR 53](https://github.com/Galwahbani/BudgetFlow/pull/53) in `main` integriert. Der [Produktionsnachweis für `bba0227`](production-v9.md) dokumentiert die Bereitstellung am 15.12.2026. Das [Bedienbeispiel](../current/user-guide.md) zeigt den Monatswechsel mit einer nachgetragenen Ausgabe.
