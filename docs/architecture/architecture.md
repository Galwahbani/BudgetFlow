# Softwarearchitektur – BudgetFlow

> Dieses Dokument beschreibt die ursprüngliche akademische Basis bzw. den damaligen Entwurfsstand. Ergänzungen und die Abgrenzung des optionalen Online-Betabetriebs siehe [Evolutionsbericht (15.12.2026)](../evolution/beta-2026-12-15.md). Historische Anforderungen und Nachweise bleiben erhalten.

## 1. Ziel und Ausgangslage

Die Softwarearchitektur beschreibt die grundlegende
Struktur, Verantwortlichkeiten und Abhängigkeiten
der Anwendung BudgetFlow.

Die Grundlage bildet die Anforderungsbasis v0.1.

BudgetFlow ist eine lokal betriebene Webanwendung
zur Verwaltung privater Einnahmen, Ausgaben,
Kategorien und monatlicher Budgets.

Die Architektur soll insbesondere eine verständliche,
wartbare und automatisiert testbare Umsetzung
der fachlichen Anforderungen ermöglichen.

## 2. Architekturtreiber

Die Architekturtreiber ergeben sich aus den
funktionalen Anforderungen, Qualitätsanforderungen
und Randbedingungen.

### 2.1 Funktionale Architekturtreiber

| Anforderungen | Architektonische Bedeutung |
|---|---|
| REQ-01 bis REQ-04, REQ-15 | Verwaltung und persistente Speicherung von Transaktionen |
| REQ-05 | Verwaltung von Kategorien und Sicherung referenzieller Integrität |
| REQ-06, REQ-13 | Zentrale Berechnung von Einnahmen, Ausgaben und Salden |
| REQ-07, REQ-14 | Verwaltung monatlicher Kategorie- und Gesamtbudgets |
| REQ-08 | Berechnung und Bewertung von Budgetrestbeträgen |
| REQ-09 | Abfrage und Filterung gespeicherter Transaktionen |
| REQ-10 | Bereitstellung aggregierter Daten für grafische Auswertungen |
| REQ-16 | Berechnung einer Finanzprognose auf Basis historischer Transaktionen |

### 2.2 Qualitätsbezogene Architekturtreiber

| Treiber | Anforderung | Priorität | Architektonische Maßnahme |
|---|---|---|---|
| Performance | NFR-01 | Should | Lokale Datenbank und prozessinterne Kommunikation |
| Benutzbarkeit | NFR-02 | Must | Einheitliche Navigation und zentrale Benutzeroberfläche |
| Zuverlässigkeit | NFR-03 | Must | Persistente Datenhaltung und transaktionale Speicherung |
| Datenschutz | NFR-04 | Must | Lokale Verarbeitung ohne externe Finanzdienste |
| Zugriffsschutz | NFR-05 | Must | Beschränkung des Webservers auf Loopback-Adressen |
| Wartbarkeit | NFR-06 | Must | Trennung fachlicher und technischer Verantwortlichkeiten |
| Kompatibilität | NFR-07 | Should | Standardisierte Webtechnologien |
| Testbarkeit | NFR-08 | Must | Unabhängige Fachlogik und abstrahierter Datenzugriff |

Besonders relevant für die Wahl des Architekturstils
sind NFR-06 und NFR-08.

NFR-03, NFR-04 und NFR-05 beeinflussen insbesondere
die Datenhaltung und die Laufzeitumgebung.

### 2.3 Technische und fachliche Randbedingungen

Die folgenden Randbedingungen begrenzen
den architektonischen Lösungsraum:

- CON-01: C# und .NET 10.
- CON-02: ASP.NET Core Razor Pages.
- CON-03: SQLite als lokale Datenbank.
- CON-07: Automatisierte Tests mit xUnit.
- CON-08: Ausschließliche Verwendung von Euro.
- CON-09: Einzelnutzerbetrieb ohne Benutzerkonto.
- CON-11: Lokaler Betrieb ohne externe Bankanbindung.
- CON-13: Verbindlicher Abgabetermin.

## 3. Betrachtete Architekturstile

### 3.1 Einfacher, eng gekoppelter Monolith

Alle Funktionen werden innerhalb einer Anwendung
ohne klar getrennte Verantwortungsbereiche umgesetzt.

Vorteile:

- Geringer anfänglicher Implementierungsaufwand.
- Einfache Installation und Bereitstellung.
- Keine verteilte Systemkommunikation.

Nachteile:

- Stärkere Kopplung zwischen Oberfläche und Fachlogik.
- Erschwerte unabhängige Prüfung der Kernlogik.
- Erhöhtes Risiko weitreichender Änderungen.

Bewertung:

Die einfache Bereitstellung ist für BudgetFlow
geeignet. Eine enge Kopplung widerspricht jedoch
den Zielen der Wartbarkeit und Testbarkeit.

### 3.2 Geschichteter modularer Monolith

Die Anwendung wird in logisch getrennte
Verantwortungsbereiche aufgeteilt.

Alle Bereiche werden gemeinsam als eine
Anwendung bereitgestellt.

Vorteile:

- Klare Verantwortlichkeiten.
- Unabhängig testbare Fachlogik.
- Begrenzung technischer Abhängigkeiten.
- Einfache lokale Bereitstellung.
- Keine verteilte Systemkommunikation.

Nachteile:

- Zusätzlicher Aufwand für Schnittstellen.
- Mehr Strukturierungsaufwand als bei einer
  sehr einfachen Anwendung.
- Gemeinsame Bereitstellung aller Module.

Bewertung:

Dieser Stil unterstützt insbesondere NFR-06
und NFR-08 und bleibt mit dem kleinen
Funktionsumfang des Projekts vereinbar.

### 3.3 Microservices

Die Anwendung wird in unabhängig bereitstellbare
Dienste aufgeteilt.

Vorteile:

- Unabhängige Bereitstellung einzelner Dienste.
- Möglichkeit unabhängiger Skalierung.
- Explizite Dienstgrenzen.

Nachteile:

- Zusätzliche Netzwerkkommunikation.
- Höherer Konfigurations- und Betriebsaufwand.
- Komplexere Fehlerbehandlung und Integrationstests.
- Erhöhter Entwicklungsaufwand.

Bewertung:

Die Vorteile unabhängiger Skalierung und
Bereitstellung werden im lokalen Einzelnutzerbetrieb
nicht benötigt.

Die zusätzliche Komplexität ist angesichts des
Projektumfangs und des Abgabetermins nicht angemessen.

## 4. Vergleich und Entscheidung

| Kriterium | Eng gekoppelter Monolith | Geschichteter Monolith | Microservices |
|---|---|---|---|
| Entwicklungsaufwand | Anfangs gering | Moderat | Hoch |
| Wartbarkeit | Eingeschränkt | Gut | Potenziell gut |
| Testbarkeit | Eingeschränkt | Gut | Gut, aber komplexere Integration |
| Lokale Bereitstellung | Einfach | Einfach | Aufwendig |
| Unabhängige Skalierung | Nicht vorgesehen | Nicht vorgesehen | Gut möglich |
| Eignung für BudgetFlow | Bedingt geeignet | Sehr gut geeignet | Unverhältnismäßig aufwendig |

Die Bewertung ist qualitativ und bezieht sich
auf den konkreten Projektkontext.

Für BudgetFlow wird ein geschichteter modularer
Monolith gewählt.

Er verbindet die einfache Bereitstellung einer
einzelnen Anwendung mit einer klaren Trennung
fachlicher und technischer Verantwortlichkeiten.

## 5. Logische Architektur

### 5.1 Präsentation – BudgetFlow.Web

Verantwortlichkeiten:

- Bereitstellung der Razor Pages.
- Verarbeitung von Benutzereingaben.
- Darstellung von Transaktionen und Auswertungen.
- Tabellarische und interaktive grafische Darstellung
  von Finanzübersichten mit lokal bereitgestelltem Chart.js.
- Navigation und Rückmeldung bei Fehlern.
- Konfiguration und Start der Anwendung.

Die Präsentation delegiert fachliche Anwendungsfälle
an die Anwendungsschicht.

### 5.2 Anwendung – BudgetFlow.Application

Verantwortlichkeiten:

- Koordination der fachlichen Anwendungsfälle.
- Organisation der Speicher- und Abfrageoperationen.
- Aufruf der fachlichen Berechnungslogik.
- Definition benötigter Datenzugriffsschnittstellen.

Die Anwendungsschicht kennt die Fachdomäne,
jedoch keine konkrete Datenbankimplementierung.

### 5.3 Fachdomäne – BudgetFlow.Domain

Verantwortlichkeiten:

- Repräsentation der zentralen Fachobjekte.
- Durchsetzung fachlicher Geschäftsregeln.
- Berechnung von Summen, Salden und Budgetzuständen.

Die Fachdomäne enthält keine direkten Abhängigkeiten
von ASP.NET Core, Entity Framework Core oder SQLite.

Persistenzabhängige Regeln, beispielsweise
Eindeutigkeitsprüfungen, werden durch die
Anwendungsschicht koordiniert und durch geeignete
Datenbankbedingungen abgesichert.

### 5.4 Infrastruktur – BudgetFlow.Infrastructure

Verantwortlichkeiten:

- Implementierung der Datenzugriffsschnittstellen.
- Datenbankzugriff über Entity Framework Core.
- Abbildung der Fachobjekte auf das Datenmodell.
- Persistente Speicherung und Abfrage in SQLite.
- Verwaltung der Datenbankmigrationen.

## 6. Abhängigkeitsregeln

Die folgenden Abhängigkeiten zwischen den
.NET-Projekten sind zulässig:

| Abhängiges Projekt | Zulässige Projektabhängigkeiten |
|---|---|
| BudgetFlow.Web | BudgetFlow.Application, BudgetFlow.Infrastructure |
| BudgetFlow.Application | BudgetFlow.Domain |
| BudgetFlow.Domain | Keine anderen BudgetFlow-Projekte |
| BudgetFlow.Infrastructure | BudgetFlow.Application, BudgetFlow.Domain |

Die direkte Abhängigkeit von BudgetFlow.Web
zu BudgetFlow.Infrastructure dient ausschließlich
der Konfiguration und Registrierung der
Infrastrukturimplementierungen beim Anwendungsstart
(Composition Root).

Die Razor PageModels greifen nicht direkt
auf Entity Framework Core oder die Datenbank zu.

Die Anwendungsschicht definiert Schnittstellen,
welche durch die Infrastruktur implementiert werden.

Die konkreten Implementierungen werden mittels
Dependency Injection bereitgestellt.

Diese Abhängigkeitsrichtung ist eine Anpassung
der klassischen Schichtenarchitektur.

Zyklische Projektabhängigkeiten sind nicht zulässig.

## 7. Laufzeitarchitektur

Die Anwendung wird auf dem lokalen Computer
des Nutzers ausgeführt.

Der Browser kommuniziert über eine lokale
HTTP- beziehungsweise HTTPS-Verbindung
mit dem ASP.NET-Core-Webserver.

Die fachlichen Komponenten befinden sich
im selben Anwendungsprozess.

Die SQLite-Datenbank wird als lokale Datei
gespeichert.

Externe Dienste sind zur regulären Nutzung
nicht erforderlich.

Der Webserver wird ausschließlich an
Loopback-Adressen gebunden.

Eine öffentliche Bereitstellung ist
nicht Bestandteil des vorgesehenen Betriebs.

## 8. Vorgesehene Projektstruktur

- src/BudgetFlow.Web/
- src/BudgetFlow.Application/
- src/BudgetFlow.Domain/
- src/BudgetFlow.Infrastructure/
- tests/BudgetFlow.UnitTests/
- tests/BudgetFlow.IntegrationTests/

Die Projekte werden innerhalb einer gemeinsamen
.NET-Solution verwaltet.

## 9. Risiken und Zielkonflikte

| Risiko oder Zielkonflikt | Maßnahme |
|---|---|
| Zusätzlicher Aufwand durch vier Projekte | Beschränkung auf tatsächlich benötigte Schnittstellen |
| Datenverlust bei Beschädigung der lokalen Datenbankdatei | Transaktionale Speicherung; Backup-Konzept außerhalb des aktuellen Funktionsumfangs |
| Zugriff durch andere lokale Prozesse | Loopback-Bindung und Schutz durch die lokale Betriebsumgebung; kein vollständiger Ersatz für Authentifizierung |
| Mögliche Performanceprobleme durch umfangreiche Abfragen | Begrenzte Testdatenmenge und spätere Performancemessungen |
| Unnötige Abstraktionen | Anwendung des YAGNI-Prinzips |
| Abweichungen zwischen Entwurf und Implementierung | Konsistenzprüfung von Diagrammen, Code und Traceability-Matrix |

## 10. Geplante Architekturüberprüfung

Die Architektur wird im weiteren Projektverlauf
anhand folgender Kriterien überprüft:

- Einhaltung der definierten Projektabhängigkeiten.
- Keine zyklischen Projektabhängigkeiten.
- Unabhängige Ausführbarkeit fachlicher Unit-Tests.
- Persistenzprüfung mittels Integrationstests.
- Prüfung der Loopback-Konfiguration.
- Performanceprüfung entsprechend NFR-01.
- Abgleich mit den funktionalen Anforderungen.

Die vorliegende Bewertung ist eine Entwurfsbewertung.
Sie stellt noch keinen Nachweis erfüllter
Qualitätsanforderungen dar.

## 11. Methodische Grundlage

Kursbuch: Software Engineering – An Introduction to
Key Activities, Processes, and Tools.

Kapitel 3: Software Architecture.

- 3.1 Architecture Fundamentals
- 3.2 Architectural Drivers
- 3.3.2 Monolithic Architecture
- 3.3.3 Layered Architecture
- 3.4.3 Architectural Decision Making
- 3.6 Attribute-Driven Design

Projektinterne Grundlage:

- [Funktionale Anforderungen](../requirements/functional-requirements.md)
- [Qualitätsanforderungen](../requirements/quality-requirements.md)
- [Randbedingungen](../requirements/constraints.md)
- [Priorisierung](../requirements/prioritization.md)
