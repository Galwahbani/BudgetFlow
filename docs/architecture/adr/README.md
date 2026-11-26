# Architecture Decision Records (ADRs)

## Ziel

Die ADRs dokumentieren zentrale
Architekturentscheidungen von BudgetFlow,
deren Begründungen und Konsequenzen.

Die Struktur orientiert sich an Kapitel 3.4.3
des Kursbuchs Software Engineering –
An Introduction to Key Activities,
Processes, and Tools.

## Entscheidungsübersicht

| ID | Entscheidung | Zentrale Qualitätsanforderungen |
|---|---|---|
| [ADR-01](ADR-01-architectural-style.md) | Geschichteter modularer Monolith | NFR-01, NFR-06, NFR-08 |
| [ADR-02](ADR-02-persistence.md) | SQLite und Entity Framework Core | NFR-01, NFR-03, NFR-04 |
| [ADR-03](ADR-03-presentation.md) | ASP.NET Core Razor Pages | NFR-01, NFR-02, NFR-04, NFR-07 |
| [ADR-04](ADR-04-dependencies.md) | Dependency Injection | NFR-06, NFR-08 |
| [ADR-05](ADR-05-local-deployment.md) | Lokale Laufzeitumgebung | NFR-03, NFR-04, NFR-05 |

## Statusmodell

- Vorgeschlagen: Entscheidung befindet sich in Prüfung.
- Akzeptiert: Entscheidung wurde fachlich freigegeben.
- Veraltet: Entscheidung ist nicht mehr relevant.
- Ersetzt: Entscheidung wurde durch einen neuen ADR ersetzt.

Die Akzeptanz eines ADRs bedeutet nicht,
dass die Entscheidung bereits implementiert
oder erfolgreich getestet wurde.

## Änderungsmanagement

Architekturentscheidungen werden über Git
versioniert und bei Änderungen nachvollziehbar
angepasst oder durch neue ADRs ersetzt.

Die Auswirkungen auf Anforderungen, Entwurf,
Implementierung und Tests werden berücksichtigt.
