# Datenmodell · V9

Die verbindliche Abbildung der Finanzdaten steht in [BudgetFlowDbContext](../../src/BudgetFlow.Infrastructure/BudgetFlowDbContext.cs). Das [ursprüngliche Schema](../design/schema.sql) bleibt eine historische Entwurfsreferenz. Für eine aktuelle Installation verwendet die Anwendung EF-Core-Migrationen.

![Getrennte Kontodaten und persönliche Finanzdaten](diagrams/accounts.svg)

Im Online-Modus speichert [AccountDbContext](../../src/BudgetFlow.Infrastructure/AccountDbContext.cs) Identity-Konten und zugehörige Merkmale in `accounts.db`. Die Konto-ID bestimmt die persönliche Datei unter `App_Data/users`. Die Zuordnung verläuft über die Anwendung. Zwischen den Dateien gibt es keinen datenbankübergreifenden Fremdschlüssel. Profilbilder liegen separat. Das lokale Modell verwendet nur eine Finanzdatenbank.

## Buchungen und Budgets

- Eine Kategorie gehört zu Einnahmen oder Ausgaben. Der normalisierte Name ist je Typ eindeutig. Eine Buchung verweist auf genau eine Kategorie und speichert einen positiven Centbetrag. Der Typ ergibt sich aus der Kategorie.
- Pro Monat gibt es höchstens ein Gesamtbudget ohne Kategorie und höchstens eine Grenze je Kategorie. Zwei gefilterte eindeutige Indizes sichern diese Regel.
- Referenzierte Kategorien können nicht über eine kaskadierende Löschung Buchungen oder Budgets entfernen.
- Die Dashboardkarte nutzt die absteigende ID als Näherung für die Erfassungsreihenfolge. Das fachliche Buchungsdatum bleibt für Monatswerte und die reguläre Liste maßgeblich. V9 benötigt keine neue Spalte.

## Sparplanung

![Sparziele und ihre Beiträge](diagrams/savings.svg)

Der Ist-Wert eines Ziels ergibt sich aus Anfangsbestand und erfassten Beiträgen. Rate, Intervall und Priorität dienen der Planung. Durch das Löschen eines Ziels entfernt die Datenbank dessen Beiträge. Zwischen Beitrag und Transaktion besteht keine automatische Buchungsbeziehung.

## Export und Löschung

Der [Profilhandler](../../src/BudgetFlow.Web/Pages/Account/Profile.cshtml.cs) liest die fünf Finanztabellen innerhalb einer Transaktion. Der JSON-Export enthält den Formatstand, den UTC-Exportzeitpunkt, EUR und Cent als Einheit. Kennwort-Hashes und Profilbilder sind kein Teil dieses Finanzexports.

Die Kontolöschung umfasst mehrere Speicherorte. Nach erfolgreicher Löschung des Identity-Kontos kann das Entfernen einzelner Dateien scheitern. Die Anwendung meldet dann den Bedarf an administrativer Unterstützung. Exporte und verschlüsselte Sicherungen unterliegen eigenen Aufbewahrungsregeln.
