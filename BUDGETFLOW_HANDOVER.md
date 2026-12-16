# BudgetFlow · Übergabe vom 17.12.2026

**Prüfstand v1.0-rc3** · RC3 baut auf RC2 und RC1 auf. Ausgangspunkt ist die Projektfassung `50e9ed6` mit [dokumentierten Korrekturen](CHANGELOG.md). Der [Prüfbericht](docs/testing/rc3.md) beschreibt Build, Regression, Browserprüfungen und Laufzeitmessungen. RC3 korrigiert die Prozentanzeige. Das Schema ist seit RC1 unverändert. Zwei in RC1 ergänzte Migrationen betreffen die Finanzdatenbank und die Online-Kontodatenbank. Die Dateibereinigung wiederholt offene Löschaufträge beim Start und alle fünf Minuten.

**Ausgangsstand für den Versionswechsel** · V9 · `bba0227` · 15.12.2026. Der frühere externe Übergabestand zu V8 bleibt als historischer Beleg erhalten. Die dort als offen beschriebene Dashboard-Änderung ist über [PR 53](https://github.com/Galwahbani/BudgetFlow/pull/53) integriert. Das alte Patchpaket darf nicht erneut auf diesen Stand angewandt werden.

## Einstieg

- [Installation und Testbefehle](README.md) und [Bedienung](docs/current/user-guide.md)
- [Architektur](docs/current/architecture.md), [Datenmodell](docs/current/data-model.md) und [Ablaufdiagramme](docs/current/diagrams/README.md)
- [V9-Prüfungen, Paket und Sicherung](docs/evolution/production-v9.md) sowie [Anforderungszuordnung](docs/traceability.md)
- [Abgabeplan](docs/planning/release-plan.md), [Eigenleistung](docs/eigenleistung.md), [Reflexion](docs/reflexion.md) und [Nutzungsnachweis](docs/ki-nutzung.md)

## Nächste Schritte

1. Vor weiteren Arbeiten Branch, Commit, Arbeitsbaum und Differenz zum vorgesehenen Ausgangsstand prüfen. Die Dokumentation nach der Bereitstellung ist vom ausgelieferten Paket zu unterscheiden.
2. Den deutschen Wortlaut der persönlichen Reflexion abschließend prüfen und die verwendeten Hilfsmittel mit den Kursvorgaben abgleichen. Für die Bewertung zählt nach Auskunft des Verfassers der Zugriff auf das GitHub-Projekt. Die manuelle Browserprüfung nach NFR-07 steht für RC3 noch aus. Git-Tag, CI-Lauf und bereitgestellte Version gesondert vergleichen.
3. Die [offenen Datenschutzpunkte](docs/datenschutz-interessenabwaegung.md) und die Aufbewahrung bis 31.12.2026 klären. Für Übungen und Regressionen isolierte Instanzen mit fiktiven Daten verwenden.
4. Änderungen über einen geprüften Pull Request führen. Zusammenführung, Tagging und Produktionswechsel jeweils nach Freigabe behandeln. Eine künftige E-Mail-Anmeldung ist bislang ein [Vorschlag](docs/planning/backlog.md).

## Betriebsgrenzen

Lokaler Betrieb mit einer SQLite-Datei und optionaler einladungsgeschützter Online-Modus bleiben getrennt. Sprache, EUR, RTL, helle und dunkle Darstellung sowie Kontotrennung müssen erhalten bleiben. Die Anwendung wird manuell mit getrennter Bereitstellung, verschlüsselter Sicherung und Rückkehrmöglichkeit aktualisiert. Der frühere V8-Anwendungsstand war nach dem V9-Wechsel noch vorhanden. Die lokale Wiederherstellungsprobe mit zwei fiktiven Konten gelang. Die Wiederherstellung einer verschlüsselten Produktionssicherung wurde damit nicht geprüft. Beim Wechsel von V9 migriert die Kontodatenbank beim Start. Die Finanzdatenbank des jeweiligen Kontos wird erst beim authentifizierten Zugriff auf das neue Schema gebracht. Eine Rückkehr zur vorherigen Anwendung darf zwischenzeitliche Kontolöschungen und offene Bereinigungsaufträge nicht rückgängig machen.
