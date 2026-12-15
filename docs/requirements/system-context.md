# Systemkontext

> Dieses Dokument beschreibt die ursprüngliche akademische Basis bzw. den damaligen Entwurfsstand. Ergänzungen und die Abgrenzung des optionalen Online-Betabetriebs siehe [Evolutionsbericht (15.12.2026)](../evolution/beta-2026-12-15.md). Historische Anforderungen und Nachweise bleiben erhalten.

## 1. Kontextfacetten

Die Analyse des Systemkontexts orientiert sich an
den vier Kontextfacetten aus Kapitel 2.4 des Kursbuchs.

### 1.1 Objektfacette (Object Facet)

BudgetFlow bildet folgende fachliche Objekte ab:

- Einnahmen
- Ausgaben
- Transaktionen
- Kategorien
- Monatliche Budgets
- Finanzielle Salden

Geldbeträge werden ausschließlich in Euro erfasst.

### 1.2 Nutzerfacette (User Facet)

Der private Nutzer verwendet BudgetFlow zur
regelmäßigen Erfassung seiner Finanzen.

Typische Nutzungsszenarien sind:

- Erfassen einer Ausgabe nach einem Einkauf.
- Erfassen einer monatlichen Einnahme.
- Festlegen eines Budgets für Lebensmittel.
- Überprüfen des monatlichen Gesamtsaldos.
- Auswerten der Einnahmen und Ausgaben eines Jahres.

Die Benutzeroberfläche wird in deutscher Sprache
bereitgestellt.

### 1.3 IT-Systemfacette (IT System Facet)

Die Anwendung wird lokal betrieben und über einen
Webbrowser aufgerufen.

Zur technischen Umgebung gehören:

- Ein Computer mit einem unterstützten Betriebssystem.
- Ein moderner Webbrowser.
- Die .NET-Laufzeitumgebung.

Eine Anbindung an externe Banken, Zahlungsdienstleister
oder Cloud-Dienste ist nicht vorgesehen.

### 1.4 Entwicklungsfacette (Development Facet)

Die Entwicklung erfolgt als individuelles
Softwareprojekt im Rahmen des Moduls Software Engineering.

Festgelegte Technologien und Werkzeuge:

- C# und .NET 10
- ASP.NET Core Razor Pages
- SQLite
- Visual Studio Code
- Git und GitHub
- PlantUML
- xUnit

Die Projektdokumentation orientiert sich an den
Vorgaben der Projektaufgabe und des Kursbuchs.

## 2. Systemgrenze

### Innerhalb des Systems

- Erfassung und Verwaltung von Transaktionen
- Kategorienverwaltung
- Budgetverwaltung
- Finanzielle Berechnungen
- Monats- und Jahresauswertungen
- Lokale Datenpersistenz

### Außerhalb des Systems

- Online-Banking
- Durchführung realer Zahlungen
- Automatischer Bankdatenimport
- Benutzerkonten und Mehrbenutzerbetrieb
- Fremdwährungen und Währungsumrechnung
- Cloud-Synchronisation
- Steuerberatung und Anlageberatung

## 3. Annahmen

| ID | Annahme |
|---|---|
| ASM-01 | Der Nutzer betreibt die Anwendung auf seinem eigenen Computer. |
| ASM-02 | Der Nutzer erfasst seine Finanzdaten manuell. |
| ASM-03 | Der Nutzer verfügt über grundlegende Kenntnisse im Umgang mit Webbrowsern. |
| ASM-04 | Alle erfassten Geldbeträge beziehen sich auf Euro. |

## 4. Methodische Grundlage

Kursbuch: Software Engineering – An Introduction to
Key Activities, Processes, and Tools.

Kapitel 2.4: Context.
Kapitel 2.4.1 bis 2.4.4: Context Facets.
