# ADR-03 – ASP.NET Core Razor Pages

## Status

Akzeptiert.

## Kontext

BudgetFlow benötigt eine deutschsprachige
Benutzeroberfläche für Datenerfassung,
Verwaltung und finanzielle Auswertungen.

Die Anwendung soll lokal über einen
Webbrowser nutzbar sein.

## Anforderungsbezug

- NFR-01: Performance
- NFR-02: Benutzbarkeit
- NFR-04: Datenschutz
- NFR-07: Browserkompatibilität
- CON-01: C# und .NET 10
- CON-02: ASP.NET Core Razor Pages
- CON-10: Deutsche Benutzeroberfläche

## Betrachtete Alternativen

1. ASP.NET Core Razor Pages:
   Seitenorientierte serverseitige Webanwendung.

2. ASP.NET Core MVC:
   Trennung von Models, Views und Controllern
   mit controllerorientierter Anwendungsstruktur.

3. Separate JavaScript-SPA mit Web-API:
   Eigenständiges Frontend mit zusätzlicher
   API- und Kommunikationsschicht.

## Entscheidung und Begründung

Die Benutzeroberfläche wird mit
ASP.NET Core Razor Pages umgesetzt.

Die seitenorientierte Struktur eignet sich
für formularbasierte Anwendungsfälle und
die Verwaltung von Finanzdaten.

Eine zusätzliche Web-API und ein separat
entwickeltes Frontend sind für den
vorgesehenen Funktionsumfang nicht erforderlich.

Benötigte Frontend-Ressourcen werden lokal
bereitgestellt, damit keine externe
Internetverbindung erforderlich ist.

Für die Gestaltung der Benutzeroberfläche wird
Bootstrap eingesetzt. Grafische Finanzübersichten
werden mit Chart.js (Version 4.5.1) umgesetzt.

Chart.js wird einschließlich der MIT-Lizenz lokal
im Webprojekt bereitgestellt. Die Diagramme verwenden
ausschließlich die von der Anwendung bereitgestellten
Auswertungsdaten.

Die fachlichen Finanzberechnungen verbleiben
in den bestehenden Fach- und Anwendungsschichten.

## Konsequenzen

Positiv:

- Einheitlicher C#- und .NET-Technologiestack.
- Überschaubarer Entwicklungsaufwand.
- Geeignet für formularbasierte Anwendungsfälle.
- Keine separate Frontend-Anwendung erforderlich.

Negativ:

- Stärkere Orientierung an serverseitigen Seiten.
- Dynamische Interaktionen können zusätzliches
  JavaScript erfordern.
- Kein separat nutzbares API-Frontend vorgesehen.

## Geplante Überprüfung

- Manuelle Prüfung zentraler Navigationswege.
- Browserkompatibilität gemäß NFR-07.
- Überprüfung der Nutzung ohne Internetverbindung.
- Durchführung der fachlichen Akzeptanztests.
