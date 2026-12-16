# Prüfung der Dokumentationsänderungen · 16.12.2026

Geprüft wurde die Arbeitskopie auf Grundlage von `bba0227` mit ergänzten Hilfe- und Datenschutzhinweisen. Die Werte in dieser Tabelle gehören zum Dokumentationsabgleich. Der [Auslieferungsnachweis](../evolution/production-v9.md) beschreibt das bereits installierte Paket.

| Prüfung | Beobachtung |
|---|---|
| .NET 10 · Release | Build ohne Warnungen und Fehler. 109 Unit- und 81 Integrationstests bestanden, keiner übersprungen. |
| Dashboard | Standalone und lokaler Online-Modus mit fiktiven Daten bestanden. Je Modus 18 Layoutkombinationen aus drei Sprachen, zwei Farbschemata und drei Breiten. |
| Hilfe | Die Suche fand die Fragen zu Karte, Plus, Auge und Kontolöschung einzeln. Aufklappen zeigte die jeweilige Übersetzung. Keine horizontale Seitenüberbreite bei 320, 390 und 1440 Pixeln. |
| Datenschutz | Speicherhinweis in beiden Betriebsarten geprüft. Im Online-Modus zusätzlich Entwurfskennzeichnung, Stand und Aufbewahrungstext gegen die drei Sprachressourcen geprüft. |

## Durchführung

1. Im Projektstamm nach der [Installationsanleitung](../../README.md) wiederherstellen und `dotnet build BudgetFlow.slnx -c Release` sowie `dotnet test BudgetFlow.slnx -c Release --no-build` ausführen.
2. Die [Dashboard-Prüfung](../evolution/dashboard-v9.md) mit Python, Playwright, Chromium und OpenSSL starten. Beim ersten Durchlauf reichte der temporäre Speicher für parallele Kopien nicht aus. Die beiden Prüfläufe wurden anschließend nacheinander mit derselben veröffentlichten Testanwendung und jeweils isolierten Arbeitsverzeichnissen erfolgreich wiederholt.
3. Je Betriebsart eine isolierte Instanz starten. Für Deutsch, Englisch und Arabisch in der Hilfe bei jeder Breite nach dem genauen Fragetext suchen, genau einen Treffer erwarten und die Antwort öffnen. Erwartete Inhalte sind die monatsunabhängige Reihenfolge, die beiden Navigationsziele, der begrenzte Sichtschutz und das Bestätigungswort `LÖSCHEN`.
4. Über den Datenschutzlink die Angaben mit den Ressourcen vergleichen. Das prüft die Anzeige der Texte. Rechtliche Bewertung, tatsächliche Logrotation und Löschvollzug sind separate Aufgaben.

Die ergänzenden Hilfe- und Datenschutzprüfungen erfolgten außerhalb der GitHub-Actions-Pipeline. Es wurden keine produktiven Konten verwendet.
