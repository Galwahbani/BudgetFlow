# Randbedingungen (Constraints)

> Dieses Dokument beschreibt die ursprüngliche akademische Basis bzw. den damaligen Entwurfsstand. Ergänzungen und die Abgrenzung des optionalen Online-Betabetriebs siehe [Evolutionsbericht (15.12.2026)](../evolution/beta-2026-12-15.md). Historische Anforderungen und Nachweise bleiben erhalten.

## 1. Ziel

Die Randbedingungen beschreiben technische,
fachliche und organisatorische Einschränkungen
für die Entwicklung von BudgetFlow.

Die Unterscheidung zwischen Qualitätsanforderungen
und Randbedingungen orientiert sich an Kapitel 2.2.3
des Kursbuchs.

## 2. Technische Randbedingungen

| ID | Randbedingung | Quelle | Priorität | Begründung |
|---|---|---|---|---|
| CON-01 | Entwicklung mit C# und .NET 10 | QS-01 | Must | Festgelegte Entwicklungsplattform |
| CON-02 | Webanwendung mit ASP.NET Core Razor Pages | QS-01 | Must | Überschaubare webbasierte Umsetzung |
| CON-03 | Lokale Datenpersistenz mit SQLite | QS-01 | Must | Keine externe Datenbankinfrastruktur erforderlich |
| CON-04 | Versionsverwaltung mit Git und GitHub | QS-02 | Must | Nachvollziehbare Projektevolution |
| CON-05 | Projektdokumentation in Markdown | QS-02 | Must | Vorgabe der Projektaufgabe |
| CON-06 | UML-Modellierung mit PlantUML | QS-01 | Must | Versionierbare Diagrammquellen |
| CON-07 | Automatisierte Tests mit xUnit | QS-01 | Must | Reproduzierbare Qualitätssicherung |

## 3. Fachliche Randbedingungen

| ID | Randbedingung | Quelle | Priorität | Begründung |
|---|---|---|---|---|
| CON-08 | Ausschließlich Euro (EUR) | QS-01 | Must | Keine Komplexität durch Währungsumrechnung |
| CON-09 | Einzelnutzerbetrieb ohne Benutzerkonto | QS-01 | Must | Begrenzung des Funktionsumfangs |
| CON-10 | Deutsche Benutzeroberfläche | QS-01 | Must | Festgelegte Sprache der Anwendung |
| CON-11 | Lokaler Betrieb ohne externe Bankanbindung | QS-01 | Must | Unabhängigkeit von externen Finanzdienstleistern |

## 4. Organisatorische Randbedingungen

Die Tabelle dokumentiert den historischen Planungsstand. Termin und Meilensteine sind aus den damaligen Unterlagen übernommen. Der [Abgabeplan](../planning/release-plan.md) ordnet den Prüfkandidaten v1.0-rc3, die bestätigten Tags bis v0.9 und die noch zu prüfenden Kursvorgaben ein. Für den Meilenstein v1.0 ist der in Git überprüfbare Zielcommit maßgeblich.

| ID | Randbedingung | Quelle | Priorität | Begründung |
|---|---|---|---|---|
| CON-12 | Individuelles Softwareprojekt | QS-02 | Must | Vorgabe der Lehrveranstaltung |
| CON-13 | Abgabe bis 18.12.2026, 23:59 Uhr | QS-02 | Must | Verbindlicher Abgabetermin |
| CON-14 | Releases v0.1, v0.2, v0.3, v0.9 und v1.0 | QS-02 | Must | Nachweis der Projektmeilensteine |
| CON-15 | Deutsche Dokumentation und englische Bezeichner im Quellcode | QS-01 | Must | Einheitliche Projektsprache |

## 5. Überprüfung

Technische Randbedingungen werden anhand
der Projektkonfiguration, des Quellcodes
und der ausführbaren Anwendung überprüft.

Fachliche Randbedingungen werden durch
System- und Akzeptanztests überprüft.

Organisatorische Randbedingungen werden
anhand der Repository-Struktur, der Git-Historie
und der finalen Abgabe überprüft.

## 6. Annahmen

Die Annahmen ASM-01 bis ASM-04 sind im Dokument
[Systemkontext](system-context.md) festgehalten.

## 7. Methodische Grundlage

Kursbuch: Software Engineering – An Introduction to
Key Activities, Processes, and Tools.

Kapitel 2.2.3: Constraints.

Projektaufgabe Software Engineering,
Wintersemester 2026/27, Hochschule Flensburg.
