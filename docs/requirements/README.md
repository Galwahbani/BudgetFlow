# Requirements Engineering – BudgetFlow

> Dieses Dokument beschreibt die ursprüngliche akademische Basis bzw. den damaligen Entwurfsstand. Ergänzungen und die Abgrenzung des optionalen Online-Betabetriebs siehe [Evolutionsbericht (15.12.2026)](../evolution/beta-2026-12-15.md). Historische Anforderungen und Nachweise bleiben erhalten.

## 1. Ziel

Dieses Verzeichnis enthält die Anforderungsartefakte
von BudgetFlow entsprechend dem Lernziel LZ1 der
Projektaufgabe Software Engineering.

Die Dokumentation orientiert sich an Kapitel 2
des Kursbuchs.

## 2. Dokumentenübersicht

| Dokument | Inhalt |
|---|---|
| [Produktvision](vision.md) | Problemstellung, Zielgruppe und Nutzen |
| [Stakeholder und Nutzerrollen](stakeholder.md) | Beteiligte und Anforderungsquellen |
| [Systemkontext](system-context.md) | Kontextfacetten, Systemgrenzen und Annahmen |
| [Funktionale Anforderungen](functional-requirements.md) | Epics, Anforderungen und Geschäftsregeln |
| [Use Cases](use-cases.md) | Standard- und Alternativszenarien |
| [Use-Case-Diagramm](use-case-diagram.svg) | UML-Modell der Anwendungsfälle |
| [PlantUML-Quelle](use-case-diagram.puml) | Bearbeitbare Diagrammquelle |
| [User Stories](user-stories.md) | Nutzeranforderungen und Akzeptanzkriterien |
| [Qualitätsanforderungen](quality-requirements.md) | Messbare nichtfunktionale Anforderungen |
| [Randbedingungen](constraints.md) | Fachliche, technische und organisatorische Einschränkungen |
| [Priorisierung](prioritization.md) | MoSCoW-Prioritäten und Begründungen |

## 3. Identifikationsschema

| Präfix | Bedeutung |
|---|---|
| SH | Stakeholder |
| QS | Anforderungsquelle |
| ROLE | Nutzerrolle |
| ASM | Annahme |
| EP | Epic |
| REQ | Funktionale Anforderung |
| BR | Geschäftsregel |
| UC | Use Case |
| US | User Story |
| AC | Akzeptanzkriterium |
| NFR | Qualitätsanforderung |
| CON | Randbedingung |

Die IDs dienen der eindeutigen Referenzierung
zwischen den Projektartefakten.

## 4. Anforderungsumfang

| Artefakttyp | Anzahl |
|---|---:|
| Funktionale Anforderungen | 16 |
| Qualitätsanforderungen | 8 |
| Randbedingungen | 15 |
| Geschäftsregeln | 9 |
| Epics | 4 |
| Use Cases | 9 |
| User Stories | 14 |
| Akzeptanzkriterien | 67 |

REQ-11 und REQ-12 sind für v1.0 zurückgestellt.

## 5. Qualitätssicherung

Die strukturelle Konsistenz der Anforderungen,
Use Cases, User Stories und Prioritäten wurde
durch automatisierte Prüfungen untersucht.

Die PlantUML-Quelle wurde syntaktisch geprüft
und das erzeugte Diagramm visuell kontrolliert.

Die Akzeptanzkriterien und Qualitätsanforderungen
bilden die Grundlage der späteren Testplanung.

Die vollständige Nachverfolgbarkeit bis zur
Implementierung und zu den Testfällen wird
im weiteren Projektverlauf ergänzt.

## 6. Weiterführende Artefakte

Die Anforderungen bilden die Grundlage für:

- Softwarearchitektur (LZ2)
- Detailentwurf (LZ3)
- Implementierung (LZ4)
- Qualitätssicherung (LZ5)
- Evolution und Konfigurationsmanagement (LZ6)
