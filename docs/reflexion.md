# Reflexion – Entwurf zur persönlichen Prüfung

**Stand:** 15.12.2026. Dieser KI-unterstützte Entwurf fasst nachweisbare Projekterfahrungen zusammen. Persönliche Lernerfahrungen, Bewertungen und die endgültige Formulierung müssen vom Entwickler vor der Abgabe geprüft und ergänzt werden.

## Vorgehen und Ergebnis

BudgetFlow wurde aus einer dokumentierten Anforderungsbasis über Architektur, Detailentwurf, Implementierung, Tests und Evolution entwickelt. Die vier Projekte trennen Darstellung, Anwendungsfälle, Fachregeln und Persistenz. Die ursprünglichen Anforderungen und Prüfergebnisse bleiben als Meilensteinnachweise erhalten. Die Erweiterungen zeigen, weshalb eine nachvollziehbare Abgrenzung zwischen ursprünglichem Umfang und späterer Evolution wichtig ist.

## Erkenntnisse aus der Beta

Die Beta hat gezeigt, dass bestandene Akzeptanzkriterien nicht alle Nutzungssituationen abdecken: Ein englischer Dezimalpunkt und lokalisierte Kategorien waren trotz vorheriger Tests problematisch. Einige Rückmeldungen betrafen dagegen bewusste fachliche Entscheidungen, etwa unabhängige Budgets und eine einfache historische Prognose. Die Änderung der Darstellung durch Planungshinweise war dafür geeigneter als eine neue Sperrregel. Die Übererfüllung von Sparzielen wurde sichtbar gemacht, ohne gespeicherte Beträge zu verändern.

## Qualitätssicherung und KI

Die Regression wurde auf 188 .NET-Tests und ergänzende Browserprüfungen erweitert. Die finalen lokalen Läufe bestanden; die Ergebnisse gelten nur für die geprüften Szenarien. Ein KI-generiertes Änderungsskript hatte zunächst einen falschen Übersetzungsschlüssel angenommen und brach kontrolliert ab. Dies unterstreicht die Notwendigkeit von Quellcodeabgleich, Sicherungen, Testausführung und kritischer Überprüfung KI-generierter Vorschläge. Der Entwickler führte die lokalen Befehle aus und stellte die tatsächlichen Ergebnisse bereit. Die Art der KI-Unterstützung ist in [ki-nutzung.md](ki-nutzung.md) dokumentiert.

## Grenzen und weitere Entwicklung

Die Beta ist kein vollständiger Sicherheits- oder Datenschutz-Audit. Die ursprünglichen Qualitätsmessungen beziehen sich auf den damaligen Stand. Größere Funktionswünsche sollten nach einer begründeten Priorisierung und einem eigenen Änderungsprozess bearbeitet werden. Die endgültige akademische Abgabe, CI und Freigabe müssen noch dokumentiert werden.

## Persönliche Ergänzung vor Abgabe

Der Entwickler ergänzt hier seine eigenen Erkenntnisse aus Architektur- und Implementierungsentscheidungen, die persönlich schwierigsten Aufgaben, den Umgang mit KI-Vorschlägen und die konkreten Verbesserungen seines Vorgehens für ein nächstes Softwareprojekt.
