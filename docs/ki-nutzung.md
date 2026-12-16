# Einsatz generativer KI

**Dokumentationsstand 16.12.2026 · Softwarestand V9, `bba0227`**

## 1. Ziel und Rahmenbedingungen

BudgetFlow ist ein individuelles Softwareprojekt. Die Unterstützung umfasste auch ausführbaren Quellcode, Tests und Entwürfe der Dokumentation. Dieser Überblick ordnet die Beiträge den Arbeitsschritten zu. Der chronologische Nachweis ab Abschnitt 9 hält fest, was zum jeweiligen Zeitpunkt geprüft war. Die endgültige Auswahl der Abgabeversion und der Abgleich mit den Vorgaben der Lehrveranstaltung stehen aus.

## 2. Verwendete Werkzeuge

Für die im bisherigen Verlauf beschriebenen Dialoge und Änderungsskripte wurde ChatGPT (OpenAI) eingesetzt. Bei V9 kam zusätzlich eine agentengestützte Entwicklungsumgebung von OpenAI mit direktem Zugriff auf eine Arbeitskopie des Repositorys zum Einsatz. Dort konnten Änderungen ausgeführt, Tests gestartet und Ergebnisse ausgewertet werden. Die authentifizierte Verbindung zum Produktionsserver stellte der Entwickler von seinem Mac aus her.

## 3. Art und Umfang der Unterstützung

| Arbeitsschritt | Umfang der generierten und automatisierten Beiträge | Projektbeleg |
|---|---|---|
| Anforderungen und Entwurf | Vorschläge für Geschäftsregeln, Use Cases und Akzeptanzkriterien, Entwürfe für Architekturentscheidungen, UML und SQL | [Anforderungen](requirements/README.md), [Entscheidungen](architecture/adr/README.md) |
| Implementierung | C# für Fachlogik, Dienste und Datenzugriff, Razor-Seiten, Skripte und Übersetzungen. Bei V9 direkte Bearbeitung der Arbeitskopie einschließlich Dashboard und Datenabfrage | [Änderung V9](evolution/dashboard-v9.md), [Quellcodeänderung](https://github.com/Galwahbani/BudgetFlow/commit/a858982) |
| Prüfung | Generierte Tests und Skripte, bei V9 auch Ausführung von Build, .NET- und Browserprüfungen in isolierter Umgebung sowie Auswertung der Ergebnisse | [Testzuordnung](traceability.md), [Browserprüfung](../tests/browser/dashboard.py) |
| Auslieferung | Arbeit an Branch und Pull Request einschließlich Zusammenführung nach Freigabe, Release-Paket, Prüfsummen und Hilfsskript für Sicherung, Wechsel und Rückkehr zur vorherigen Version | [Bereitstellungsnachweis](evolution/production-v9.md) |
| Dokumentation | Strukturierung, Textentwürfe, Analyse der Abweichungen zwischen früheren Berichten und V9, Ergänzungen zu Bedienung, Diagrammen, Nutzungsnachweis und Reflexionsentwurf | [Übergabe](../BUDGETFLOW_HANDOVER.md), [Reflexion](reflexion.md) |

## 4. Eigenständige Entscheidungen und Eigenleistung

Der bisherige Nachweis nennt die Wahl des Themas und von C#, die Begrenzung des Entwurfs und den Vorschlag zur Finanzprognose als Entscheidungen des Entwicklers. Für V9 sind insbesondere folgende Vorgaben und Tätigkeiten nachvollziehbar.

- **Bedienung.** Der Entwickler legte fest, dass drei zuletzt erfasste Buchungen, ein direkter Zugang zum Formular und ein Augensymbol ergänzt werden. Der ursprüngliche interaktive Saldoverlauf sollte direkt unter der Karte erhalten bleiben.
- **Betrieb.** Der Entwickler gab den vorhandenen Server, die getrennte Bereitstellung, den Erhalt der Daten und die verschlüsselte Sicherung mit Rückkehrmöglichkeit vor. Er beschrieb das bisherige Sicherungsverfahren und entschied über den Produktionswechsel.
- **Ausführung.** Der Entwickler führte die Vorprüfung und das vorbereitete Bereitstellungsskript am Mac aus und meldete die Ergebnisse einschließlich `V9_ACTIVE` zurück. Die einzelnen Prüfschritte innerhalb des Skripts liefen automatisiert.

Die Wahl der Abfrage nach absteigender ID und die technische Umsetzung der Tab-Speicherung sind dokumentierte Implementierungsdetails. Eine persönliche Herleitung oder vollständige Einzelprüfung dieser Lösungen ist durch die Freigabe allein nicht belegt.

## 5. Prüfung und Überarbeitung generierter Ergebnisse

Ein konkreter Prüffall für die V9-Vorgabe ist eine nachträglich erfasste Ausgabe für den Vormonat. Sie soll oben auf der Karte erscheinen, ohne die Summe des aktuellen Monats zu verändern. Die Tests trennen deshalb Erfassungsreihenfolge, Buchungsdatum und Monatsauswahl. Der Browserlauf prüft außerdem, ob der Saldoverlauf unmittelbar auf die Karte folgt und nach dem Aufheben des Sichtschutzes bedienbar bleibt.

Für die fachliche Prüfung lässt sich dieser Fall unabhängig mit zwei fiktiven Monaten im [Bedienleitfaden](current/user-guide.md) nachvollziehen. Die persönliche Bewertung der Lösung bleibt Bestandteil der Abgabeprüfung.

## 6. Fehler und Grenzen der Unterstützung

Beim Beta-Skript V3 stimmte der angenommene Übersetzungsschlüssel `Category.Sonstige` nicht mit den getrennten Schlüsseln für Einnahmen und Ausgaben überein. Das Skript brach vor der Änderung ab. V4 berücksichtigte beide Schlüssel. Vor einer automatischen Ersetzung sollten daher die vorhandenen Schlüssel und ihre fachliche Bedeutung geprüft werden.

Bei V9 ließ sich die erste vorgeschlagene Dateiübertragung am Mac wegen eines fehlenden Kommandozeilenwerkzeugs nicht ausführen. Die Übertragung erfolgte anschließend per Download mit Prüfsummenvergleich. Auch die externe HTTPS-Prüfung in der Entwicklungsumgebung scheiterte am Zertifikatsabgleich. Für die Produktionsaussage ist daher die Rückmeldung des tatsächlich ausgeführten Mac-Skripts maßgeblich.

## 7. Qualitätssicherung und Nachvollziehbarkeit

Für V9 liegen 109 bestandene Unit- und 81 bestandene Integrationstests vor. Der separate Browserlauf prüfte unter anderem 36 Layoutkombinationen. [CI-Lauf 49655041004](https://github.com/Galwahbani/BudgetFlow/actions/runs/49655041004) gehört zum zusammengeführten Stand. Die Zahlen beziehen sich auf verschiedene Prüfarten. Sie belegen weder individuelle Urheberschaft noch vollständige Sicherheit. Ein angemeldeter Produktionsdurchlauf und eine vollständige Rücksicherung sind nicht nachgewiesen.

## 8. Reflexion und persönliche Lernerfahrungen

Für die [persönliche Reflexion](reflexion.md) wurde ein zusammenhängender Text in der Ich-Form generiert. Die erste Fassung konzentrierte sich auf V9. Auf Wunsch des Entwicklers wurde die Reflexion auf den gesamten Projektverlauf erweitert. Als Grundlage dienten die ursprünglichen Anforderungen, Architekturentscheidungen, die Versionsgeschichte, Abnahme- und Betaberichte sowie die Vorgaben und Rückmeldungen des Entwicklers zur Übersicht und zur Bereitstellung am Mac. Die Formulierung der Lernerfahrungen und der geplanten Verbesserungen ist ein Vorschlag. Die persönliche Prüfung und Bestätigung dieser Aussagen durch den Entwickler steht noch aus.

## 9. Chronologischer Nutzungsnachweis

Die folgenden Einträge geben den jeweiligen Zwischenstand wieder. Die Datierung orientiert sich an der Versionsgeschichte dieser Datei. Frühe Hinweise auf ausstehende Tests gelten für den jeweiligen Meilenstein. Ergebnisse späterer Läufe stehen in den nachfolgenden Einträgen. Eine fachliche Einzelprüfung durch den Entwickler lässt sich aus einem erfolgreichen Testlauf allein nicht ableiten.

### 26.11.2026 · Projektbeginn

#### Verwendetes Werkzeug

ChatGPT (OpenAI)

#### Art und Umfang der Nutzung

Generative KI wurde als unterstützendes Werkzeug im Rahmen
der Projektentwicklung eingesetzt.

Die bisherigen Einsatzbereiche umfassen:

- Unterstützung bei der Projektplanung und Strukturierung
- Diskussion technischer Lösungsansätze
- Hilfestellung bei der Einrichtung der Entwicklungsumgebung
- Entwurf und sprachliche Gestaltung der Projektdokumentation

#### Beispielhafte Prompts

- Welche Technologien eignen sich für ein webbasiertes
  Haushaltsbuch mit C#?
- Wie lässt sich das Projekt sinnvoll strukturieren?
- Wie kann die Entwicklungsumgebung unter macOS
  eingerichtet und konfiguriert werden?

#### Eigenleistung und Qualitätssicherung

Die Auswahl des Projektthemas und der Programmiersprache
sowie die Einrichtung und Überprüfung der Entwicklungsumgebung
wurden durch den Entwickler vorgenommen.

KI-generierte Vorschläge dienen als Arbeitsgrundlage.
Durchgeführte Prüfungen und Anpassungen werden dokumentiert.
Die vertiefte fachliche Prüfung erfolgt im weiteren Projektverlauf.

Die Verantwortung für die technischen Entscheidungen,
die Funktionsfähigkeit der Anwendung und die eingereichten
Projektartefakte liegt beim Entwickler.

Weitere Einsatzbereiche sowie durchgeführte Prüfungen
und Anpassungen werden im Projektverlauf ergänzt.

### 26.11.2026 · Requirements Engineering

**Einsatzbereich:** Unterstützung bei der Erstellung, Strukturierung und Prüfung der Anforderungsartefakte sowie bei der Formulierung von Geschäftsregeln, Use Cases, User Stories und Akzeptanzkriterien. Unterstützung bei der Erstellung der PlantUML-Quelle und der automatisierten Konsistenzprüfungen.

**Beispielhafte Prompts:**

- Wie lassen sich die Anforderungen an BudgetFlow entsprechend Kapitel 2 des Kursbuchs dokumentieren?
- Wie können Use Cases und überprüfbare Akzeptanzkriterien aus den funktionalen Anforderungen abgeleitet werden?
- Wie lassen sich messbare Qualitätsanforderungen formulieren und nach MoSCoW priorisieren?

**Eigenleistung und Qualitätssicherung:** Auswahl des Projektthemas und Festlegung des Funktionsumfangs sowie der grundlegenden technischen und fachlichen Rahmenbedingungen. Eigenständige Einrichtung und Überprüfung der Entwicklungsumgebung, Durchführung automatisierter Konsistenzprüfungen, lokale Generierung des UML-Diagramms und Verwaltung der Projektartefakte mittels Git und GitHub. Die KI-generierten Vorschläge wurden gemeinsam überprüft und bei Bedarf angepasst.

### 28.11.2026 · Softwarearchitektur und Detailentwurf

**Einsatzbereich:** KI-Unterstützung bei der Auswahl
und Begründung der Architektur, der Erstellung von ADRs,
der Formulierung von Entwurfsdokumenten sowie der
Erstellung von PlantUML-Quellen und des SQL-Referenzschemas.

**Beispielhafte Prompts:**

- Welche Architektur eignet sich für eine lokale
  Haushaltsbuch-Anwendung mit C# und SQLite?
- Wie lassen sich die zentralen Klassen und ihre
  Beziehungen entsprechend dem Kursbuch modellieren?
- Wie kann der Entwurf auf den Umfang eines
  individuellen Hochschulprojekts begrenzt werden?

**Eigenleistung und Qualitätssicherung:** Festlegung
der technischen Rahmenbedingungen, Entscheidung für
einen überschaubaren Projektumfang, lokale Generierung
der UML-Diagramme, Durchführung der Struktur- und
Syntaxprüfungen sowie Verwaltung der Änderungen
über Git und GitHub.

Der zunächst umfangreichere Entwurfsansatz wurde
auf Wunsch des Entwicklers vereinfacht, ohne die
bestehenden Architekturentscheidungen aufzugeben.
Die KI-generierten Entwürfe bilden die Grundlage
für die nachfolgende Implementierung und Überprüfung.


### 28.11.2026 · Implementierung

**Einsatzbereich:** KI-gestützte Erstellung von C#-Quellcode
für Fachklassen, Finanzberechnungen, Repository-Schnittstellen
und SQLite-Persistenz. Unterstützung bei der Einrichtung
von Entity Framework Core, Dependency Injection und Migrationen
sowie bei der Analyse von Git- und Formatierungsproblemen.

**Beispielhafte Arbeitsaufträge und Prompts (sinngemäß):**

- Fortsetzung der Implementierung anhand des vorhandenen
  Architektur- und Klassenentwurfs.
- Unterstützung bei der Behebung aufgetretener Git-Fehler.
- Überprüfung der Build- und Migrationsergebnisse.
- Überprüfung des aktuellen Dokumentationsstands.

**Eigenleistung und Qualitätssicherung:** Lokale Ausführung
der Entwicklungs- und Git-Befehle, Verwaltung der Branches
und Pull Requests sowie Durchführung der Build-Prüfungen.

Die Initialmigration wurde lokal in einer temporären
SQLite-Datenbank ausgeführt. Die erzeugten Tabellen und
die neun vordefinierten Kategorien wurden anhand der
Konsolenausgabe überprüft.

Die vollständige fachliche Prüfung der Implementierung
durch automatisierte Tests und die persönliche Vertiefung
des Quellcodes stehen noch aus.

### 01.12.2026 · Anwendungsservices

KI-gestützte Erstellung der vier Anwendungsservices,
der Datentransferobjekte und der Eingabevalidierung
auf Grundlage des bestehenden Entwurfs.

Die Kompilierung wurde lokal erfolgreich durchgeführt.
Die funktionale Überprüfung durch automatisierte Tests
steht noch aus.

### 03.12.2026 · Benutzeroberfläche und grafische Auswertungen

**Einsatzbereich:** KI-gestützte Erstellung von C#-,
Razor-, HTML- und JavaScript-Code für die Benutzeroberfläche,
Transaktionsverwaltung, Kategorienverwaltung,
Budgetverwaltung und finanzielle Auswertungen.
Unterstützung bei der lokalen Einbindung von Chart.js
sowie bei der Behebung von Validierungs- und
Kompilierungsproblemen.

**Beispielhafte Arbeitsaufträge und Prompts (sinngemäß):**

- Implementierung der Benutzeroberfläche anhand
  der bestehenden Anwendungsservices.
- Verbesserung der deutschen Datumsformate.
- Aufteilung der Transaktionsansicht.
- Ergänzung interaktiver Finanzdiagramme mit Tooltips.

**Eigenleistung und Qualitätssicherung:** Übernahme
und lokale Integration der KI-generierten Codevorschläge,
Durchführung der Build-Prüfungen sowie manuelle Prüfung
der Funktionen im Browser durch den Entwickler.

Die Verbesserung der Datumsdarstellung, die getrennten
Transaktionsansichten sowie interaktive Diagramme
wurden auf Anregung des Entwicklers umgesetzt.

Die systematische automatisierte Prüfung und die
abschließende fachliche Überprüfung stehen noch aus.

### 04.12.2026 · Finanzprognose

**Einsatzbereich:** KI-Unterstützung bei der Spezifikation
von REQ-16 und BR-09, der Erstellung des Use Cases,
der User Story und der Akzeptanzkriterien sowie bei
der Implementierung der Prognoselogik und Benutzeroberfläche.

**Beispielhafte Arbeitsaufträge und Prompts (sinngemäß):**

- Erweiterung der Finanzübersichten um eine Finanzprognose.
- Berechnung zukünftiger Salden anhand historischer Daten.
- Darstellung der Prognose mit interaktiven Diagrammen.
- Integration in die bestehende Softwarearchitektur.

**Eigenleistung und Qualitätssicherung:** Die Erweiterung
wurde vom Entwickler vorgeschlagen. Die KI-generierten
Codevorschläge wurden lokal integriert, kompiliert und
durch den Entwickler im Browser geprüft.

Die Prognose verwendet einfache historische
Durchschnittswerte anstelle komplexer Vorhersagemodelle.

Die automatisierte Überprüfung der Berechnungen
erfolgt in der anschließenden Qualitätssicherungsphase.

### 04.12.2026 · Qualitätssicherung – Unit-Tests

**Einsatzbereich:** KI-Unterstützung bei der Auswahl
geeigneter Testszenarien, der Erstellung von xUnit-Tests
und der Zuordnung zu Anforderungen und Geschäftsregeln.

**Eigenleistung und Qualitätssicherung:** Lokale
Integration und Ausführung der Testimplementierung
durch den Entwickler. Überprüfung der tatsächlichen
Konsolenausgaben und Dokumentation der Testergebnisse.

Alle 53 ausgeführten Unit-Tests waren erfolgreich.
Die Ergebnisse werden nicht mit einer vollständigen
Anforderungs- oder Quellcodeabdeckung gleichgesetzt.

### 04.12.2026 · Qualitätssicherung – Integrationstests

**Einsatzbereich:** KI-Unterstützung bei der Erstellung
isolierter SQLite-Testdatenbanken, der Implementierung
von Integrationstests und der Auswahl fachlich
relevanter Testszenarien.

**Eigenleistung und Qualitätssicherung:** Lokale
Integration, Kompilierung und Ausführung der Tests
durch den Entwickler. Überprüfung der tatsächlichen
Testergebnisse anhand der Konsolenausgaben.

Alle 24 Integrationstests und alle 53 Unit-Tests
wurden erfolgreich ausgeführt.

Persönliche Finanzdaten wurden nicht verwendet.

### 04.12.2026 · Continuous Integration

**Einsatzbereich:** KI-Unterstützung bei der Erstellung
des GitHub-Actions-Workflows und der CI-Dokumentation.

**Eigenleistung und Qualitätssicherung:** Einrichtung
des Workflows im Repository durch den Entwickler,
Ausführung über GitHub Actions und Überprüfung der
tatsächlichen Build- und Testergebnisse.

Die erste CI-Ausführung war erfolgreich.

### Externe Beta-Auswertung und Regression – 15.12.2026

**Werkzeug:** ChatGPT (OpenAI). Die KI hat den externen Testbericht
fachlich eingeordnet, Fehler von Erweiterungswünschen unterschieden,
Änderungsskripte für C#, Razor, JavaScript und Ressourcen erstellt,
xUnit- und Playwright-Tests vorbereitet, Konsolenausgaben ausgewertet
und Dokumentationsentwürfe erstellt.

**Beispielhafte Arbeitsaufträge (sinngemäß):** Zunächst die Gültigkeit
der Beta-Bedenken bewerten, ohne Änderungen vorzunehmen; anschließend
die bestätigten Korrekturen umsetzen und automatisiert testen.

**Nachvollziehbarkeit und Prüfung:** Die erzeugten Skripte wurden vom
Entwickler lokal ausgeführt. Eine falsche Annahme der KI über den
Ressourcenschlüssel `Category.Sonstige` führte zum kontrollierten
Abbruch von V3 vor der Änderung. V4 verwendete die getrennten Schlüssel
für sonstige Einnahmen und Ausgaben. V4, V5 und V6 wurden anschließend
anhand der tatsächlichen lokalen Build- und Testausgaben überprüft.
Die finalen Läufe ergaben 188 bestandene .NET-Tests, 140 bestandene
Standalone-Browserprüfungen und 17 bestandene Online-Szenarien.

Die KI hat keinen direkten Zugriff auf die lokale Entwicklungsumgebung
oder produktive Konten gehabt. Der Entwickler hat die Befehle ausgeführt;
KI-Vorschläge und diese Dokumentation bedürfen der fachlichen und
persönlichen Prüfung durch den Entwickler. Die Testquote ist kein
Nachweis vollständiger Abdeckung, Sicherheit oder Fehlerfreiheit.
CI und produktive Basisprüfung für `020cf00` sind erfolgreich abgeschlossen.

### Authentifizierungsvalidierung V8 – 15.12.2026

**Werkzeug:** ChatGPT (OpenAI). Die KI hat auf Grundlage der vorhandenen Authentifizierung und des externen Testberichts das Änderungsskript, mehrsprachige Ressourcen, Razor-/C#-/JavaScript-/CSS-Änderungen und einen erweiterten Playwright-Runner vorbereitet sowie die bereitgestellte Quellcode-Differenz und Testausgabe ausgewertet.

**Arbeitsaufträge (sinngemäß):** Richtige Fehlermeldungen am betroffenen Feld, Fokus/Scrollen und Erhalt nicht sensibler Eingaben; Live-Passwortregeln und Bestätigung; alle drei Sprachen; bestehende Einladung und generische Anmeldefehler beibehalten; automatisierte Regression ohne produktive Daten.

**Prüfung:** Der Entwickler hat die Skripte lokal ausgeführt. Tatsächliche Ergebnisse: 109 Unit-Tests, 79 Integrationstests, 23 Online-Szenarien bestanden, keine fehlgeschlagenen oder nicht ausgeführten Prüfungen. Die KI hat keinen direkten Zugriff auf die lokale Entwicklungsumgebung oder produktive Konten. Der Entwickler prüft Code, Entscheidungen und Dokumentation selbst. Die 140 früheren Browserprüfungen wurden in V8 nicht erneut ausgeführt. CI und produktive Freigabe von V8 stehen noch aus; keine vollständige Sicherheits- oder Barrierefreiheitsprüfung.

**Nachtrag zum Freigabestand.** Die oben noch offene V8-Prüfung wurde später abgeschlossen. [CI für V8](https://github.com/Galwahbani/BudgetFlow/actions/runs/49636702646) war erfolgreich. Am 15.12.2026 folgte die Bereitstellung von `48d29a0`.

### 15.12.2026 · Dashboard und Bereitstellung V9

**Arbeitsauftrag, sinngemäß.** Die letzten drei Buchungen mit Direkteinstieg und Sichtschutz ergänzen, den interaktiven Verlauf beibehalten, Regressionen prüfen und den kontrollierten Wechsel von V8 vorbereiten.

**Ablauf.** Die Entwicklungsumgebung bearbeitete die Arbeitskopie, führte Build und Tests aus und bereitete die Auslieferung vor. [Pull Request 53](https://github.com/Galwahbani/BudgetFlow/pull/53) führte die Evolution einschließlich V9 in `main` zusammen. Der Entwickler führte die Produktionsschritte über das bereitgestellte Skript aus. Abschnitt 4 ordnet die Entscheidungen zu. Der [Prüfbericht](evolution/production-v9.md) trennt die Nachweise nach Umgebung.

### 16.12.2026 · Dokumentationsabgleich

Auf Wunsch des Entwicklers wurden frühere Angaben mit dem Quellcode, der Versionsgeschichte und den gemeldeten Ergebnissen abgeglichen. Der Auftrag umfasste auch die Überarbeitung dieser Offenlegung. Anschließend wurde auf Wunsch des Entwicklers die Reflexion in der Ich-Form ausgearbeitet. Die persönliche Durchsicht und der Abgleich mit der Originalaufgabe bleiben offen.

### 16.12.2026 · Auswertung der externen Tests

Die Unterstützung umfasste die Zuordnung der englischen und arabischen Antworten über die Fragenummern, die Berechnung der Häufigkeiten und Mittelwerte sowie die deutschsprachigen Zusammenfassungen und Diagramme. Der technische Einzelbericht wurde separat ausgewertet und mit Quellcode und Prüfergebnissen verglichen. Auch die Zuordnung zum Kursbuch, der Abgleich der Querverweise und die Erstellung der ZIP-Fassung erfolgten mit Unterstützung. Die Berichte enthalten zusammengefasste Ergebnisse. Rohdaten und Kontokennungen sind nicht Teil des Projekts.
