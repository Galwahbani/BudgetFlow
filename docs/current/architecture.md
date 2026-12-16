# Architektur und Betrieb · v1.0-rc3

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

## Kontodaten und Verantwortlichkeiten

Der [Profilhandler](../../src/BudgetFlow.Web/Pages/Account/Profile.cshtml.cs) prüft Benutzer, Kennwort, Kontosperre und Bestätigungswort. Für den Export und die Löschung ruft er Schnittstellen aus Application auf. Die Dienste in Infrastructure kapseln die SQLite-Transaktion, die Dateipfade und den Löschauftrag. `Program.cs` registriert die Implementierungen und ordnet jedem angemeldeten Konto seine eigene Datenbank zu. Die Anfragen für ein Konto durchlaufen im selben Prozess eine gemeinsame Sperre. Für mehrere parallele Serverinstanzen wäre diese Sperre allein unzureichend.

Die Kontodatenbank speichert die Löschung der Identität und den Auftrag zur Dateibereinigung gemeinsam. Den Dateizugriff kann SQLite nicht zurückrollen. Daher versucht der Dienst die Bereinigung unmittelbar nach dem Commit. Bei einem Fehler greift der [Hintergrunddienst](../../src/BudgetFlow.Web/Services/AccountCleanupWorker.cs) beim nächsten Durchlauf wieder auf den Auftrag zu. Der [Ablauf](diagrams/delete.svg) zeigt beide Fehlerfälle.

## Betrieb und Nachweise

Die [Sequenzdiagramme](diagrams/README.md) zeigen Anmeldung, Dashboard und Löschung. Der [Produktionsbericht](../evolution/production-v9.md) dokumentiert Paket, Sicherung, Wechsel und Grenzen der Prüfung. Die ursprüngliche lokale Offline-Prüfung deckt weder die Online-Anmeldung noch die Verfügbarkeit des Servers ab.

## Auslastung auf der Startseite und der Budgetseite

Der [FinancialCalculator](../../src/BudgetFlow.Domain/FinancialCalculator.cs) liefert die tatsächlichen Ausgaben und die Differenz zum Limit. Das [BudgetStatusDto](../../src/BudgetFlow.Application/Models.cs) berechnet daraus die Auslastung, die Warnstufe, die notwendige Genauigkeit und den begrenzten Wert für Balken und Kreis. Beide Seiten nutzen denselben Wert. [MoneyDisplay](../../src/BudgetFlow.Web/MoneyDisplay.cs) übernimmt die sprachabhängige Formatierung. Eine Überschreitung bleibt im Text sichtbar. Die [Tests](../testing/rc3.md) decken auch die für Hilfstechnologien ausgegebenen Werte ab.
