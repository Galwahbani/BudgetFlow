# ADR-04 – Dependency Injection und Abhängigkeitsrichtung

## Status

Akzeptiert.

## Kontext

Die fachliche Kernlogik soll unabhängig
von konkreten technischen Implementierungen
entwickelt und getestet werden können.

Direkte Abhängigkeiten zwischen Fachlogik
und Datenbankzugriff würden die Wartbarkeit
und Testbarkeit beeinträchtigen.

## Anforderungsbezug

- NFR-06: Wartbarkeit
- NFR-08: Testbarkeit
- CON-07: Automatisierte Tests mit xUnit

## Betrachtete Alternativen

1. Direkte Instanziierung konkreter Klassen:
   Geringer anfänglicher Aufwand, jedoch
   stärkere Kopplung zwischen Komponenten.

2. Dependency Injection über Schnittstellen:
   Abhängigkeiten werden von außen bereitgestellt.

3. Service Locator:
   Zentrale Auflösung von Diensten,
   jedoch weniger sichtbare Abhängigkeiten.

## Entscheidung und Begründung

BudgetFlow verwendet Dependency Injection
mit expliziten Konstruktorabhängigkeiten.

Die Anwendungsschicht definiert die benötigten
Datenzugriffsschnittstellen.

Die Infrastrukturschicht stellt die konkreten
Implementierungen dieser Schnittstellen bereit.

Die Registrierung erfolgt beim Start
der Webanwendung im Composition Root.

Die Fachdomäne besitzt keine Abhängigkeit
von ASP.NET Core, EF Core oder der Infrastruktur.

Die Projektabhängigkeiten entsprechen
den Regeln in architecture.md.

Schnittstellen werden dort verwendet,
wo sie eine fachlich oder technisch
relevante Abhängigkeit entkoppeln.

## Konsequenzen

Positiv:

- Explizite und nachvollziehbare Abhängigkeiten.
- Austauschbare Datenzugriffsimplementierungen.
- Unabhängig testbare Anwendungslogik.
- Geringere Kopplung zwischen Fachlogik und Technik.

Negativ:

- Zusätzlicher Aufwand für Schnittstellen.
- Fehlerhafte Dienstregistrierungen können
  zu Laufzeitfehlern führen.
- Lebensdauer registrierter Dienste muss
  berücksichtigt werden.

## Geplante Überprüfung

- Prüfung der .NET-Projektabhängigkeiten.
- Prüfung auf zyklische Abhängigkeiten.
- Prüfung der Dienstregistrierung.
- Unit-Tests ohne Webserver und produktive Datenbank.

## Weiterführende Dokumentation

[Softwarearchitektur](../architecture.md)
