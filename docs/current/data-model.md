# Datenmodell · v1.0-rc3

Die verbindliche Abbildung der Finanzdaten steht in [BudgetFlowDbContext](../../src/BudgetFlow.Infrastructure/BudgetFlowDbContext.cs). Das [ursprüngliche Schema](../design/schema.sql) bleibt eine historische Entwurfsreferenz. Für eine aktuelle Installation verwendet die Anwendung EF-Core-Migrationen.

![Getrennte Kontodaten und persönliche Finanzdaten](diagrams/accounts.svg)

Im Online-Modus speichert [AccountDbContext](../../src/BudgetFlow.Infrastructure/AccountDbContext.cs) Identity-Konten und zugehörige Merkmale in `accounts.db`. Die Konto-ID bestimmt die persönliche Datei unter `App_Data/users`. Die Zuordnung verläuft über die Anwendung. Zwischen den Dateien gibt es keinen datenbankübergreifenden Fremdschlüssel. Profilbilder liegen separat. Das lokale Modell verwendet nur eine Finanzdatenbank.

## Buchungen und Budgets

- Eine Kategorie gehört zu Einnahmen oder Ausgaben. Der normalisierte Name ist je Typ eindeutig. Eine Buchung verweist auf genau eine Kategorie und speichert einen positiven Centbetrag. Der Typ ergibt sich aus der Kategorie.
- Pro Monat gibt es höchstens ein Gesamtbudget ohne Kategorie und höchstens eine Grenze je Kategorie. Zwei gefilterte eindeutige Indizes sichern diese Regel.
- Referenzierte Kategorien können nicht über eine kaskadierende Löschung Buchungen oder Budgets entfernen.
- Die Dashboardkarte nutzt die absteigende ID als Näherung für die Erfassungsreihenfolge. Das fachliche Buchungsdatum bleibt für Monatswerte und die reguläre Liste maßgeblich. V9 benötigt keine neue Spalte.

Die [Finanzmigration](../../src/BudgetFlow.Infrastructure/Migrations/20261216214900_ValidateFinancialWrites.cs) ergänzt SQLite-Trigger für neue und geänderte Datensätze. Sie verlangen ganzzahlige Centwerte, den Monatsersten im ISO-Format und bei Kategoriegrenzen eine Ausgabenkategorie. Ein Typwechsel einer Kategorie mit Budget ist gesperrt. Die Migration lässt vorhandene Werte unberührt. Bei späteren Tabellenneuanlagen müssen die Trigger mit übernommen werden. Bei konkurrierenden Anlageversuchen übersetzen die Repositories eine Verletzung des eindeutigen Index in die bekannte Meldung für ein vorhandenes Budget bzw. eine vorhandene Kategorie. [SQLite-Prüfungen](../../tests/BudgetFlow.IntegrationTests/DatabaseConstraintTests.cs)

## Sparplanung

![Sparziele und ihre Beiträge](diagrams/savings.svg)

Der Ist-Wert eines Ziels ergibt sich aus Anfangsbestand und erfassten Beiträgen. Rate, Intervall und Priorität dienen der Planung. Durch das Löschen eines Ziels entfernt die Datenbank dessen Beiträge. Zwischen Beitrag und Transaktion besteht keine automatische Buchungsbeziehung.

## Export und Löschung

Der [Exportdienst](../../src/BudgetFlow.Infrastructure/FinancialExport.cs) liest die fünf Finanztabellen innerhalb einer Transaktion. Der JSON-Export enthält den Formatstand, den UTC-Exportzeitpunkt, EUR und Cent als Einheit. Kennwort-Hashes und Profilbilder sind kein Teil dieses Finanzexports.

Die [Kontomigration](../../src/BudgetFlow.Infrastructure/Migrations/Accounts/20261216215000_AddPendingAccountCleanups.cs) führt die Tabelle `PendingAccountCleanups` ein. Die einzige Spalte `AccountId` ist der Primärschlüssel. Der Auftrag muss nach dem Entfernen des Benutzerkontos bestehen können und hat deshalb keinen Fremdschlüssel auf `AspNetUsers`. Das Löschen der Identität und das Anlegen des Auftrags erfolgen in einer Transaktion. Bei Fehlschlag wird beides zurückgerollt.

Die [Bereinigung](../../src/BudgetFlow.Infrastructure/AccountCleanup.cs) prüft vor jedem Versuch, ob ein Auftrag vorliegt und die ID zu keinem aktiven Konto gehört. Sie entfernt Datenbank, Begleitdateien, Profilbild und temporäres Bild. Bereits fehlende Dateien zählen als erledigt. Erst nach vollständigem Erfolg entfällt der Auftrag. Die Warteschlange erfasst Löschungen ab Einführung dieser Migration. Für frühere Restdateien gibt es keine nachträgliche Zuordnung. Exporte und verschlüsselte Sicherungen unterliegen eigenen Aufbewahrungsregeln.
