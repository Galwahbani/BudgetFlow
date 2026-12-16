# Continuous Integration – BudgetFlow

> Historischer Prüfbericht zum jeweils angegebenen Stand. Die [Evolutionsübersicht](../evolution/evolution-overview.md) ordnet die Prüfungen bis V9 zu. Die damaligen Messreihen werden nicht als neu ausgeführt dargestellt.

## 1. Ziel

Automatisierte Überprüfung von Änderungen
durch GitHub Actions.

## 2. Konfiguration

Workflow:

    .github/workflows/ci.yml

Auslöser:

- Push auf den main-Branch.
- Pull Requests mit main als Zielbranch.
- Manuelle Ausführung.

Die Ausführung erfolgt auf einem Ubuntu-Runner
mit dem .NET-10-SDK.

## 3. Ablauf

1. Checkout des Repositorys.
2. Einrichtung des .NET-SDKs.
3. Wiederherstellung der Abhängigkeiten.
4. Kompilierung der Solution in Release-Konfiguration.
5. Ausführung der Unit- und Integrationstests.

Fehler beim Build oder bei der Testausführung
führen zu einem fehlgeschlagenen CI-Job.

## 4. Erste erfolgreiche Ausführung

| Kennzahl | Ergebnis |
|---|---|
| Datum | 04.12.2026 |
| Pull Request | #44 |
| Workflow-Run-ID | 47441669068 |
| Betriebssystem | Ubuntu |
| Build | Erfolgreich |
| Unit-Tests | 53 von 53 erfolgreich |
| Integrationstests | 24 von 24 erfolgreich |
| Fehlgeschlagene Tests | 0 |
| Jobdauer | 38 Sekunden |
| Gesamtstatus | Erfolgreich |

Nachweis:

https://github.com/Galwahbani/BudgetFlow/actions/runs/47441669068

## 5. Bewertung

Die automatisierten Tests können unabhängig von
der lokalen Entwicklungsumgebung ausgeführt werden.

Dadurch werden Änderungen reproduzierbar überprüft
und Fehler können frühzeitig erkannt werden.

Die CI-Pipeline ersetzt keine manuellen
Akzeptanztests oder Usability-Prüfungen.

## 6. Nachvollziehbarkeit

Zugehöriges GitHub Issue: #43.

## 7. Beta-Korrekturen am 15.12.2026

Commit `020cf00`, manuell ausgelöster [Workflow 49620683251](https://github.com/Galwahbani/BudgetFlow/actions/runs/49620683251): erfolgreich. Der lokale V8-Prüflauf umfasst 188 .NET-Tests und 23 Online-Szenarien; zum Zeitpunkt des lokalen Laufs stand die CI für V8 noch aus. Die lokalen Playwright-Prüfungen sind nicht als Teil dieses CI-Laufs ausgewiesen.

## 8. Bestätigte Nachträge V8 und V9

| Commit | GitHub Actions | Ergebnis |
|---|---|---|
| V8 · `48d29a0` | [49636702646](https://github.com/Galwahbani/BudgetFlow/actions/runs/49636702646) | erfolgreich |
| V9 · `bba0227` | [49655041004](https://github.com/Galwahbani/BudgetFlow/actions/runs/49655041004) | erfolgreich |

Der [Workflow](../../.github/workflows/ci.yml) führt Build und .NET-Tests aus. Der [Browserlauf](../evolution/dashboard-v9.md) und der [manuelle Produktionswechsel](../evolution/production-v9.md) sind getrennte Nachweise.
