# Coding-Standard

## Ziel

Einheitlicher, verständlicher und wartbarer Quellcode
für die Anwendung BudgetFlow.

## Namenskonventionen

- Englische Bezeichner im Quellcode.
- PascalCase für Klassen, Methoden und Eigenschaften.
- camelCase für lokale Variablen und Parameter.
- Präfix I für Schnittstellen.
- Suffix Async für asynchrone Methoden.
- Deutsche Projektdokumentation und deutsche Standardoberfläche.
- Neue Bedienhinweise in der Evolution über die gemeinsamen Ressourcen
  für Deutsch, Englisch und Arabisch pflegen. RTL und beide Farbschemata prüfen.

## Formatierung

- Einrückung mit vier Leerzeichen.
- Einheitliche Klammerformatierung.
- Aussagekräftige und verständliche Bezeichner.
- Keine unnötigen Kommentare oder ungenutzten Codeabschnitte.
- Möglichst eine zentrale Klasse pro Datei.

## Entwurfsregeln

- Klare Trennung von Darstellung, Anwendungslogik,
  Fachlogik und Datenzugriff.
- Beachtung der festgelegten Projektabhängigkeiten.
- Kapselung fachlicher Regeln in den Fachklassen.
- Vermeidung unnötiger Code-Duplikate und Abstraktionen.

## Fehlerbehandlung

- Validierung von Benutzereingaben.
- Verständliche Fehlermeldungen für den Benutzer.
- Keine Speicherung fachlich ungültiger Daten.

## Finanzberechnungen

- Verwendung von decimal für Geldbeträge und Berechnungen.
- Speicherung von Geldbeträgen als ganzzahlige Cent-Werte.
- Keine Verwendung von float oder double für Geldbeträge.

## Dokumentation und Qualitätssicherung

- Aussagekräftige XML-Kommentare für zentrale Klassen
  und öffentliche Schnittstellen.
- Erfolgreiche Kompilierung vor dem Abschluss
  einer Implementierungsaufgabe.
- Überprüfung fachlicher Regeln durch automatisierte Tests.
- Prüfung der Einhaltung des Coding-Standards im Code-Review.
