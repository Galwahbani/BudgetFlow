# Komponenten und Verteilung – BudgetFlow

> Dieses Dokument beschreibt die ursprüngliche akademische Basis bzw. den damaligen Entwurfsstand. Ergänzungen und die Abgrenzung des optionalen Online-Betabetriebs siehe [Evolutionsbericht (15.12.2026)](../evolution/beta-2026-12-15.md). Historische Anforderungen und Nachweise bleiben erhalten.

## 1. Ziel

Dieses Dokument beschreibt die logische Struktur
und die vorgesehene Laufzeitumgebung von BudgetFlow.

Die Modellierung basiert auf der Softwarearchitektur
und den Architekturentscheidungen ADR-01 bis ADR-05.

## 2. Komponentendiagramm

![UML-Komponentendiagramm](component-diagram.svg)

[PlantUML-Quelle](component-diagram.puml)

### 2.1 Komponenten

| ID | Komponente | Verantwortung |
|---|---|---|
| COMP-01 | BudgetFlow.Web | Benutzeroberfläche, Formulare, Navigation und Anwendungsstart |
| COMP-02 | BudgetFlow.Application | Koordination der Anwendungsfälle und Definition der Datenzugriffsschnittstellen |
| COMP-03 | BudgetFlow.Domain | Fachobjekte, Geschäftsregeln und finanzielle Berechnungen |
| COMP-04 | BudgetFlow.Infrastructure | Implementierung des Datenzugriffs, EF Core und Migrationen |
| COMP-05 | SQLite | Persistente relationale Datenhaltung |

COMP-01 bis COMP-04 entsprechen den vier
vorgesehenen .NET-Projekten.

COMP-05 beschreibt den persistenten Datenspeicher
und ist kein eigenständiges .NET-Projekt.

### 2.2 Schnittstellen

| ID | Schnittstelle | Anbieter | Nutzer | Zweck |
|---|---|---|---|---|
| IF-01 | HTTP(S) | COMP-01 | Webbrowser | Seitenaufrufe und Formularübermittlung |
| IF-02 | Application Services | COMP-02 | COMP-01 | Ausführung fachlicher Anwendungsfälle |
| IF-03 | Repository Contracts | COMP-04 | COMP-02 | Speicherung und Abfrage von Fachobjekten |

IF-03 wird in der Anwendungsschicht definiert.
Die konkreten Implementierungen befinden sich
in der Infrastrukturschicht.

IF-02 und IF-03 beschreiben Gruppen fachlicher
beziehungsweise technischer Schnittstellen.

Die einzelnen C#-Schnittstellen, Methoden und
Datentypen werden im Detailentwurf spezifiziert.

Die Schnittstellen IF-02 und IF-03 verwenden
prozessinterne Methodenaufrufe.

Es handelt sich nicht um externe Netzwerk-APIs.

### 2.3 Projektabhängigkeiten

| Abhängige Komponente | Zielkomponente | Begründung |
|---|---|---|
| COMP-01 | COMP-02 | Aufruf der Anwendungslogik |
| COMP-01 | COMP-04 | Registrierung der Infrastruktur im Composition Root |
| COMP-02 | COMP-03 | Nutzung der Fachobjekte und Geschäftsregeln |
| COMP-04 | COMP-02 | Implementierung der definierten Repository-Verträge |
| COMP-04 | COMP-03 | Persistenz der Fachobjekte |

COMP-03 besitzt keine Abhängigkeit von anderen
BudgetFlow-Projekten.

Die Abhängigkeit von COMP-01 zu COMP-04
ist ausschließlich für die technische
Initialisierung vorgesehen.

Razor PageModels greifen nicht unmittelbar
auf EF Core oder SQLite zu.

### 2.4 Zuordnung der funktionalen Anforderungen

| Anforderungen | Anwendungsfälle | Beteiligte Komponenten |
|---|---|---|
| REQ-01, REQ-02 | UC-01 | COMP-01 bis COMP-05 |
| REQ-03 | UC-02 | COMP-01 bis COMP-05 |
| REQ-04 | UC-03 | COMP-01 bis COMP-05 |
| REQ-09, REQ-15 | UC-04 | COMP-01, COMP-02, COMP-04, COMP-05 |
| REQ-05 | UC-05 | COMP-01 bis COMP-05 |
| REQ-06, REQ-10, REQ-13 | UC-06 | COMP-01 bis COMP-05 |
| REQ-16 | UC-09 | COMP-01 bis COMP-05 |
| REQ-07, REQ-14 | UC-07 | COMP-01 bis COMP-05 |
| REQ-08 | UC-08 | COMP-01 bis COMP-05 |

Die Zuordnung beschreibt die vorgesehenen
primären Verantwortlichkeiten.

Die konkrete Nachverfolgbarkeit bis zu Klassen,
Methoden und Testfällen wird im weiteren
Projektverlauf ergänzt.

## 3. Verteilungsdiagramm

![UML-Verteilungsdiagramm](deployment-diagram.svg)

[PlantUML-Quelle](deployment-diagram.puml)

### 3.1 Laufzeitknoten

| ID | Knoten | Beschreibung |
|---|---|---|
| NODE-01 | Lokaler Computer | Physisches Gerät des Nutzers |
| NODE-02 | Webbrowser | Darstellung und Bedienung der Anwendung |
| NODE-03 | .NET-Laufzeitumgebung | Ausführung der ASP.NET-Core-Anwendung |

Alle Knoten befinden sich auf demselben
physischen Computer.

### 3.2 Deployment-Artefakte

| ID | Artefakt | Zugehörige Komponente |
|---|---|---|
| ART-01 | BudgetFlow.Web.dll | COMP-01 |
| ART-02 | BudgetFlow.Application.dll | COMP-02 |
| ART-03 | BudgetFlow.Domain.dll | COMP-03 |
| ART-04 | BudgetFlow.Infrastructure.dll | COMP-04 |
| ART-05 | budgetflow.db | COMP-05 |

Die vier Anwendungsassemblies werden
gemeinsam bereitgestellt und innerhalb
eines Anwendungsprozesses ausgeführt.

Die HTML-, CSS- und JavaScript-Ressourcen
werden durch den Webbrowser verarbeitet.

### 3.3 Kommunikationswege

Der Browser kommuniziert über HTTP beziehungsweise
HTTPS mit dem lokalen Webserver.

Der Webserver wird ausschließlich an
Loopback-Adressen gebunden.

Die Anwendungsbestandteile kommunizieren
innerhalb desselben Prozesses.

SQLite wird über die Infrastrukturschicht
angesprochen und speichert die Daten
in einer lokalen Datenbankdatei.

Eine externe Netzwerkverbindung ist
für die reguläre Nutzung nicht erforderlich.

## 4. Bezug zu den Qualitätsanforderungen

| Anforderung | Architektonische Unterstützung | ADR |
|---|---|---|
| NFR-01 | Prozessinterne Kommunikation und lokaler Datenzugriff | ADR-01, ADR-02, ADR-03 |
| NFR-02 | Zentrale Präsentationskomponente und Navigation | ADR-03 |
| NFR-03 | Persistente SQLite-Datenbank | ADR-02, ADR-05 |
| NFR-04 | Lokale Datenverarbeitung und Frontend-Ressourcen | ADR-02, ADR-03, ADR-05 |
| NFR-05 | Beschränkung auf Loopback-Schnittstellen | ADR-05 |
| NFR-06 | Getrennte Komponenten und explizite Schnittstellen | ADR-01, ADR-04 |
| NFR-07 | Browserbasierte Benutzeroberfläche | ADR-03 |
| NFR-08 | Unabhängige Fachlogik und abstrahierter Datenzugriff | ADR-01, ADR-04 |

## 5. Geplante Überprüfung

- Abgleich der Komponenten mit der Projektstruktur.
- Prüfung der zulässigen Projektabhängigkeiten.
- Prüfung der Schnittstellenimplementierungen.
- Überprüfung der lokalen Webserver-Bindung.
- Prüfung des persistenten Datenzugriffs.
- Durchführung der geplanten Qualitätsprüfungen.

Die Diagramme beschreiben die Sollarchitektur.
Ihre Übereinstimmung mit der späteren Implementierung
muss im weiteren Projektverlauf überprüft werden.

## 6. Methodische Grundlage

Kursbuch: Software Engineering – An Introduction to
Key Activities, Processes, and Tools.

Kapitel 3.4.1: Notations for Documenting Architectures.

- Abbildung 3.6: Component Diagram
- Abbildung 3.7: Deployment Diagram

Projektinterne Grundlagen:

- [Softwarearchitektur](architecture.md)
- [Architecture Decision Records](adr/README.md)
- [Qualitätsanforderungen](../requirements/quality-requirements.md)
