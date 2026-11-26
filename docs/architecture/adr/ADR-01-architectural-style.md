# ADR-01 – Geschichteter modularer Monolith

## Status

Akzeptiert.

## Kontext

BudgetFlow ist eine lokale Einzelnutzeranwendung
mit begrenztem Funktionsumfang.

Die Fachlogik soll unabhängig von der Benutzeroberfläche
und der Datenbank entwickelt und getestet werden können.

## Anforderungsbezug

- NFR-01: Performance
- NFR-06: Wartbarkeit
- NFR-08: Testbarkeit
- CON-09: Einzelnutzerbetrieb
- CON-13: Abgabetermin

## Betrachtete Alternativen

1. Eng gekoppelter Monolith:
   Einfache Bereitstellung, jedoch erhöhte Kopplung
   zwischen fachlichen und technischen Bestandteilen.

2. Geschichteter modularer Monolith:
   Klare Verantwortlichkeiten bei gemeinsamer
   Bereitstellung als eine Anwendung.

3. Microservices:
   Unabhängige Bereitstellung und Skalierung,
   jedoch zusätzlicher Kommunikations- und Betriebsaufwand.

## Entscheidung und Begründung

BudgetFlow wird als geschichteter modularer
Monolith umgesetzt.

Die Anwendung besteht aus vier .NET-Projekten:

- BudgetFlow.Web
- BudgetFlow.Application
- BudgetFlow.Domain
- BudgetFlow.Infrastructure

Der gewählte Stil unterstützt die Wartbarkeit
und unabhängige Testbarkeit der Fachlogik.

Alle Komponenten werden gemeinsam bereitgestellt.
Eine verteilte Architektur ist für den lokalen
Einzelnutzerbetrieb nicht erforderlich.

## Konsequenzen

Positiv:

- Klare Trennung der Verantwortlichkeiten.
- Unabhängig testbare Fachlogik.
- Einfache lokale Bereitstellung.
- Keine Netzwerkkommunikation zwischen Fachkomponenten.

Negativ:

- Zusätzlicher Strukturierungsaufwand.
- Schnittstellen müssen definiert und gepflegt werden.
- Komponenten werden gemeinsam bereitgestellt.

## Geplante Überprüfung

- Prüfung der Projektstruktur und Abhängigkeiten.
- Unabhängige Ausführung fachlicher Unit-Tests.
- Abgleich mit NFR-06 und NFR-08.

## Weiterführende Dokumentation

[Softwarearchitektur](../architecture.md)
