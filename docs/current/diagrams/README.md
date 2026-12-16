# UML zur Evolution · V9

Die Diagramme ergänzen die [historischen Architekturunterlagen](../../architecture/architecture.md). Sie stellen die für den jeweiligen Ablauf relevanten Teile dar. Beim Kontomodell sind nur ausgewählte Identity-Tabellen abgebildet. Der Dashboard-Ablauf fasst die Monatsberechnung zusammen.

| Ansicht | Abbildung | PlantUML |
|---|---|---|
| Online-Beta · Bereitstellung V9 | [SVG](deployment.svg) | [Quelle](deployment.puml) |
| BudgetFlow · Projektabhängigkeiten | [SVG](components.svg) | [Quelle](components.puml) |
| Zuordnung der Finanzdaten · Online-Modus | [SVG](accounts.svg) | [Quelle](accounts.puml) |
| Sparplanung · Gespeicherte und berechnete Werte | [SVG](savings.svg) | [Quelle](savings.puml) |
| Registrierung und Anmeldung · Online-Modus | [SVG](auth.svg) | [Quelle](auth.puml) |
| Übersicht · Zwei zeitliche Bezüge | [SVG](dashboard.svg) | [Quelle](dashboard.puml) |
| Konto löschen · Abbruch und Restdateien | [SVG](delete.svg) | [Quelle](delete.puml) |

Zur Reproduktion mit Java, Graphviz und PlantUML 1.2025.4 aus dem Projektstamm ausführen. Die Umgebungsvariable `PLANTUML_JAR` verweist auf die lokal installierte JAR-Datei.

    java -jar "$PLANTUML_JAR" -charset UTF-8 -nometadata -tsvg docs/current/diagrams/*.puml

## Registrierung und Anmeldung

![Anmeldung](auth.svg)

## Übersicht

![Monatsbezug und zuletzt erfasste Buchungen](dashboard.svg)

## Kontolöschung

![Kontolöschung mit möglichem Fehler beim Entfernen von Dateien](delete.svg)
