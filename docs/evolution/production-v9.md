# Produktionsnachweis V9 · 15.12.2026

Der Betreiber meldete nach der manuellen Bereitstellung `V9_ACTIVE` und die erfolgreiche externe HTTPS-Prüfung zurück. Die Angaben zum Server beruhen auf diesem Protokoll und den im Bereitstellungsskript geprüften Bedingungen.

| Zuordnung | Nachweis |
|---|---|
| Vorgänger | V8 · `48d29a0` · [CI 49636702646](https://github.com/Galwahbani/BudgetFlow/actions/runs/49636702646) |
| Änderung | [Dashboard V9](dashboard-v9.md) · `a858982` · [Pull Request 53](https://github.com/Galwahbani/BudgetFlow/pull/53) |
| Bereitgestellter Stand | `main` · [bba022766af55de65bc80ce687dba86d4242f264](https://github.com/Galwahbani/BudgetFlow/commit/bba022766af55de65bc80ce687dba86d4242f264) |
| Automatische Prüfung | [GitHub Actions 49655041004](https://github.com/Galwahbani/BudgetFlow/actions/runs/49655041004) · erfolgreich |
| Paket | `BudgetFlow-V9-bba0227-linux-x64.tar.gz` · frameworkabhängig, ASP.NET Core 10 |
| SHA-256 des Pakets | `c7b9f5b5d5471aa4e0608d8c6d0993d766f0359a3b857101cd2874e3163bb1d1` |
| Laufkennung | `20261215T221129Z-89cf538f608b` |

## Welche Prüfung belegt welche Aussage?

| Umgebung | Befund | Grenze |
|---|---|---|
| Isolierter Release-Build | 109 Unit- und 81 Integrationstests bestanden, keine übersprungen | 190 .NET-Tests. Die CI baut und testet ebenfalls, ihre Ergebnisse werden nicht addiert. |
| Lokaler Browserlauf | Kartenreihenfolge, Direkteinstieg, Diagramme, Sichtschutz und Trennung zweier Testkonten. 36 Layoutkombinationen aus zwei Betriebsarten, drei Sprachen, zwei Farbschemata und drei Breiten | Eigener Chromium-Lauf mit fiktiven Daten. Kein vollständiger neuer Lauf der V5- oder V8-Szenarien. |
| Produktionsvorprüfung | V8-Binärdatei, Verknüpfungen, Dienste, Speicherplatz, HTTPS-Weiterleitung und öffentliche Kontoseiten geprüft | Ohne Anmeldung |
| Sicherung und Wechsel | `BACKUP_READY`, `SWITCHING`, `AWAITING_EXTERNAL_CHECK`, `V9_ACTIVE` | Der Wechsel gelang ohne Rückkehr zu V8. |
| Öffentliches HTTPS vom Mac | Startseite leitet zur Anmeldung um (302), Anmeldung und Registrierung liefern 200, Prüfsumme des Sichtschutzskripts stimmt | Der zusätzliche Abruf aus der Entwicklungsumgebung scheiterte am TLS-Zertifikatsabgleich. |

## Ablauf und Wiederherstellung

1. Das Skript verglich die Prüfsumme des Pakets und entpackte es in ein separates Verzeichnis. Die bestehenden Verknüpfungen zu Kontodaten und Konfiguration blieben erhalten.
2. Während der ersten Dienstunterbrechung prüfte es die SQLite-Dateien und leitete Anwendung, Konfiguration und Daten als komprimierten Datenstrom direkt an GPG weiter. Die symmetrische AES-256-Verschlüsselung erfolgte mit interaktiver Eingabe. Das Skript prüfte die Prüfsumme und las die Archivstruktur über einen entschlüsselten Datenstrom.
3. V8 startete erneut. Erst nach der unabhängigen SHA-256-Prüfung der verschlüsselten Kopie auf dem Mac begann die zweite Unterbrechung für den Verzeichniswechsel.
4. Die Serverprüfung kontrollierte Dienste, Verknüpfungen, Datenbankintegrität, Anwendungsdatei und HTTPS. Bei ausbleibender externer Bestätigung innerhalb von 90 Sekunden war eine automatische Rückkehr zur vorherigen Anwendung vorgesehen. Die Daten blieben getrennt. V9 erforderte keine Schemamigration.

**Offen bleiben** ein angemeldeter Produktionsdurchlauf und eine vollständige Rücksicherung in einer abgeschotteten Umgebung. Vor einer Wiederherstellung müssen seit dem Sicherungszeitpunkt erfolgte Löschungen berücksichtigt werden. Sicherungen, Zugangsdaten und Produktionskonfiguration bleiben außerhalb der Versionsverwaltung.

Die [akademische Abgabe](../planning/release-plan.md) hat eigene Meilensteine. Die Kennung V9 bezeichnet die bereitgestellte Beta.
