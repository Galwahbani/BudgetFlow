# ADR-05 – Lokale Laufzeitumgebung und Zugriffsschutz

> Dieses Dokument beschreibt die ursprüngliche akademische Basis bzw. den damaligen Entwurfsstand. Ergänzungen und die Abgrenzung des optionalen Online-Betabetriebs siehe [Evolutionsbericht (15.12.2026)](../../evolution/beta-2026-12-15.md). Historische Anforderungen und Nachweise bleiben erhalten.

## Status

Akzeptiert.

## Kontext

BudgetFlow verarbeitet persönliche Finanzdaten.

Die Anwendung ist für einen einzelnen Nutzer
auf dessen lokalem Computer vorgesehen.

Eine Benutzerverwaltung und ein öffentlicher
Internetzugriff gehören nicht zum Funktionsumfang.

## Anforderungsbezug

- NFR-03: Datenpersistenz
- NFR-04: Datenschutz
- NFR-05: Lokaler Zugriffsschutz
- CON-09: Einzelnutzerbetrieb
- CON-11: Lokaler Betrieb

## Betrachtete Alternativen

1. Lokaler Betrieb über Loopback-Schnittstellen:
   Zugriff ausschließlich vom lokalen Computer.

2. Bereitstellung im lokalen Netzwerk:
   Zugriff von weiteren Geräten mit zusätzlichem
   Bedarf an Zugriffsschutz und Authentifizierung.

3. Öffentliche Cloud-Bereitstellung:
   Ortsunabhängiger Zugriff, jedoch zusätzliche
   Sicherheits- und Betriebsanforderungen.

## Entscheidung und Begründung

BudgetFlow wird als lokal gestartete
ASP.NET-Core-Anwendung bereitgestellt.

Der Webserver wird in der vorgesehenen
Startkonfiguration ausschließlich an
Loopback-Adressen gebunden.

Die Anwendung verwendet eine lokale
SQLite-Datenbankdatei.

Externe Dienste und externe Frontend-Ressourcen
sind für die reguläre Nutzung nicht erforderlich.

Die Datenbankdatei und lokale Konfigurationen
werden nicht in das Git-Repository aufgenommen.

Zustandsändernde Formulare verwenden den
Antiforgery-Schutz von ASP.NET Core.

Diese Entscheidung entspricht dem vorgesehenen
Einzelnutzerbetrieb und vermeidet die zusätzliche
Komplexität einer öffentlichen Bereitstellung.

## Konsequenzen

Positiv:

- Keine externe Übertragung von Finanzdaten erforderlich.
- Keine Cloud-Infrastruktur erforderlich.
- Nutzung ohne aktive Internetverbindung.
- Kein Zugriff von anderen Netzwerkgeräten
  über die vorgesehenen Webserver-Schnittstellen.

Negativ:

- Kein Zugriff von anderen Geräten vorgesehen.
- Keine automatische Synchronisierung.
- Keine Benutzerverwaltung.
- Kein Schutz vor sämtlichen lokalen
  Prozessen oder Schadsoftware.
- Die Datenbankdatei ist nicht automatisch verschlüsselt.

Die Loopback-Bindung ersetzt keine
Benutzerauthentifizierung für einen
öffentlichen oder mehrbenutzerfähigen Betrieb.

## Geplante Überprüfung

- Prüfung der tatsächlichen Webserver-Bindung.
- Lokaler Zugriffsversuch über localhost.
- Zugriffsversuch von einem anderen Netzwerkgerät.
- Durchführung zentraler Use Cases ohne Internet.
- Kontrolle externer Netzwerkanfragen.
- Prüfung des Antiforgery-Schutzes.
- Prüfung der Git-Ignore-Konfiguration.
