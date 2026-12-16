# Architektur und Betrieb · V9

Die [lokale Architektur](../architecture/architecture.md) bleibt ausführbar. Dieselben vier Projekte unterstützen den optionalen Online-Modus. Die Moduswahl und die Zuordnung der Datenbank erfolgen in [Program.cs](../../src/BudgetFlow.Web/Program.cs).

![Komponenten und Projektabhängigkeiten](diagrams/components.svg)

| Projekt | Verantwortung am Beispiel der Übersicht |
|---|---|
| Web | `IndexModel` ermittelt den Monat, ruft die Dienste auf und stellt dem Razor-Template Monatswerte und letzte Buchungen bereit. |
| Application | `OverviewService` bereitet die Monatsdaten auf. `TransactionService` fragt über `ITransactionRepository` die zuletzt erfassten Einträge ab. |
| Domain | Fachobjekte und Berechnungen wie `Money` und `FinancialCalculator` sind von Darstellung und SQLite unabhängig. |
| Infrastructure | `TransactionRepository` setzt die Abfrage über EF Core um. `BudgetFlowDbContext` bildet die Finanzdaten ab. `AccountDbContext` verwaltet die Identitätsdaten. |

## Zwei Betriebsarten

Lokal verwendet die Anwendung `budgetflow.db` im Anwendungsverzeichnis. Kontoseiten sind deaktiviert. Im Online-Modus leitet nginx HTTPS-Anfragen an die lokale ASP.NET-Core-Anwendung weiter. Der Dienst läuft unter systemd. Konfiguration und Nutzdaten überdauern den Austausch des Anwendungsverzeichnisses.

![Bereitstellung der geschlossenen Online-Beta](diagrams/deployment.svg)

Die Online-Registrierung prüft die Einladung vor einer Kontooperation. ASP.NET Core Identity speichert Passwort-Hashes und stellt nach erfolgreicher Anmeldung ein geschütztes Cookie aus. Das Ticket läuft nach vier Stunden ohne gleitende Verlängerung ab. Kontosperren, Anfragelimits und Formularschutz ergänzen die Anmeldung.

Die Anwendung prüft die Identität und leitet den Dateinamen der persönlichen SQLite-Datenbank aus der Konto-ID ab. Sie initialisiert diese Datenbank beim ersten geschützten Zugriff im laufenden Prozess. Die ID stammt aus der geprüften Identität. Das [Datenmodell](data-model.md) erläutert die Trennung von Konto- und Finanzdaten.

## Betrieb und Nachweise

Die [Sequenzdiagramme](diagrams/README.md) zeigen Anmeldung, Dashboard und Löschung. Der [Produktionsbericht](../evolution/production-v9.md) dokumentiert Paket, Sicherung, Wechsel und Grenzen der Prüfung. Die ursprüngliche lokale Offline-Prüfung deckt weder die Online-Anmeldung noch die Verfügbarkeit des Servers ab.
