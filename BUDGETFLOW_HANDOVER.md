# BudgetFlow · Übergabe vom 16.12.2026

**Letzter bestätigter Produktionsstand** · V9 · `bba0227` · 15.12.2026. Der frühere externe Übergabestand zu V8 bleibt als historischer Beleg erhalten. Die dort als offen beschriebene Dashboard-Änderung ist über [PR 53](https://github.com/Galwahbani/BudgetFlow/pull/53) integriert. Das alte Patchpaket darf nicht erneut auf diesen Stand angewandt werden.

## Einstieg

- [Installation und Testbefehle](README.md) und [Bedienung](docs/current/user-guide.md)
- [Architektur](docs/current/architecture.md), [Datenmodell](docs/current/data-model.md) und [Ablaufdiagramme](docs/current/diagrams/README.md)
- [V9-Prüfungen, Paket und Sicherung](docs/evolution/production-v9.md) sowie [Anforderungszuordnung](docs/traceability.md)
- [Abgabeplan](docs/planning/release-plan.md), [Reflexion](docs/reflexion.md) und [Nutzungsnachweis](docs/ki-nutzung.md)

## Nächste Schritte

1. Vor weiteren Arbeiten Branch, Commit, Arbeitsbaum und Differenz zum vorgesehenen Ausgangsstand prüfen. Die Dokumentation nach der Bereitstellung ist vom ausgelieferten Paket zu unterscheiden.
2. Abgabeumfang, persönliche Reflexion und Nachweise anhand der Originalaufgabe prüfen. Bei der erneuten Prüfung am 16.12.2026 zeigte der Remote-Tag `v0.9` auf `bba0227`. Der Tag `v1.0` ist noch offen.
3. Die [offenen Datenschutzpunkte](docs/datenschutz-interessenabwaegung.md) und die Aufbewahrung bis 31.12.2026 klären. Für Übungen und Regressionen isolierte Instanzen mit fiktiven Daten verwenden.
4. Änderungen über einen geprüften Pull Request führen. Zusammenführung, Tagging und Produktionswechsel jeweils nach Freigabe behandeln. Eine künftige E-Mail-Anmeldung ist bislang ein [Vorschlag](docs/planning/backlog.md).

## Betriebsgrenzen

Lokaler Betrieb mit einer SQLite-Datei und optionaler einladungsgeschützter Online-Modus bleiben getrennt. Sprache, EUR, RTL, helle und dunkle Darstellung sowie Kontotrennung müssen erhalten bleiben. Die Anwendung wird manuell mit getrennter Bereitstellung, verschlüsselter Sicherung und Rückkehrmöglichkeit aktualisiert. Der frühere V8-Anwendungsstand war nach dem V9-Wechsel noch vorhanden. Ein vollständiger Wiederherstellungstest steht aus.
