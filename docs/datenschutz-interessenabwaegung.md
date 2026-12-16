# BudgetFlow – Interessenabwägung und Datenschutzentscheidungen

**Ursprüngliche Bewertung vom 13.12.2026 · Technischer Nachtrag vom 16.12.2026 in Abschnitt 7 · Befragung und Auswertung in Abschnitt 9**

**Verantwortlicher:** Ghaleb Al-Wahbani

**Geltungsbereich:** freiwilliger, einladungsgeschützter Online-Betatest des studentischen Softwareprojekts BudgetFlow.

**Stand der Erprobung.** Der Verantwortliche billigte am 13.12.2026 die Kernverarbeitung für den geschlossenen Test mit persönlich eingeladenen Personen. Die [Bereitstellung von V9](evolution/production-v9.md) und die [Rückmeldungen aus der Beta](testing/beta-befragung.md) belegen, dass die Erprobung stattgefunden hat. Abschnitt 6 hält die damals offenen Prüfpunkte fest. Ihr Abschluss vor Beginn der Tests ist anhand der Unterlagen nicht feststellbar. Eine Freigabe für einen größeren Nutzerkreis ist offen.

## 1. Berechtigtes Interesse (Art. 6 Abs. 1 lit. f DSGVO)

Das konkrete Interesse besteht darin, die implementierten Funktionen, Bedienbarkeit, Zuverlässigkeit und Sicherheit des Projekts unter realistischen Mehrbenutzerbedingungen zu erproben, Fehler zu erkennen und einen funktionsfähigen Testbetrieb aufrechtzuerhalten. Der Test ist zeitlich begrenzt und freiwillig; eine kommerzielle Nutzung oder Werbeauswertung ist nicht vorgesehen.

## 2. Erforderlichkeit

| Zweck | Erforderliche Verarbeitung und weniger eingriffsintensive Alternativen |
|---|---|
| Kontoverwaltung und Trennung der Testdaten | Pseudonyme Benutzernamen, Passwort-Hashes, Konto-IDs und Sicherheitsmerkmale. Reine lokale Tests erlauben keine gleichwertige Prüfung der Online-Kontotrennung; echte Namen, E-Mail-Adressen oder echte Finanzdaten sind hierfür nicht erforderlich. |
| Funktionserprobung | Fiktive Transaktionen, Kategorien, Budgets, Sparziele und Sparbeiträge. Echte Finanzdaten sind nicht erforderlich. |
| Sicherheit und Fehleranalyse | Begrenzte technische Verbindungs- und Fehlerdaten, IP-basierte Begrenzung von Anfragen. Keine vollständige Aufzeichnung von Formulareingaben erforderlich. |
| Wiederherstellung | Verschlüsselte, zeitlich begrenzte Sicherung der für die Wiederherstellung erforderlichen Daten und Konfiguration. Keine dauerhaften zusätzlichen Kopien vorgesehen. |

Die Erforderlichkeit ist bei Änderungen des Testumfangs erneut zu prüfen. Freiwilligkeit allein ist kein Nachweis der Erforderlichkeit. Optionale Profilbilder und Anzeigenamen sind nicht Bestandteil der pauschalen Freigabe der Kernverarbeitung; die gesonderte Rechtsgrundlagenprüfung bleibt offen. Fiktive Namen und nicht personenbezogene Beispielbilder sind vorzuziehen.

## 3. Abwägung und Schutzmaßnahmen

Die Testpersonen können bei transparenter Information vor der Registrierung eine Verarbeitung von Kontodaten und begrenzten technischen Protokollen erwarten. Dennoch bestehen Risiken durch unbefugte Zugriffe, Verknüpfbarkeit von Daten, versehentliche Eingabe echter personenbezogener Informationen und unvollständige Löschungen. Das Risiko wird durch Einladungsschutz, pseudonyme Konten, HTTPS, Passwort-Hashing, getrennte Finanzdatenbanken, Zugriffskontrollen, die Nutzung fiktiver Testdaten, begrenzte Protokollaufbewahrung und verschlüsselte Sicherungsarchive reduziert. Keine zusätzliche Verschlüsselung der laufenden SQLite-Datenbanken auf Datenbankebene. Die praktische Kontotrennung und vollständige Löschung sind im Rahmen der Abnahme noch zu prüfen.

**Ergebnis:** Für die erforderliche Kernverarbeitung des begrenzten Betatests erscheint Art. 6 Abs. 1 lit. f DSGVO unter den beschriebenen Bedingungen vertretbar. Der Verantwortliche hat diese vorläufige Bewertung gebilligt. Die Freigabe gilt nicht für jede optionale Verarbeitung oder für beliebige spätere Nutzungen. Gesetzlich erforderliche Datenschutzmaßnahmen stützen sich, soweit einschlägig, auf Art. 6 Abs. 1 lit. c DSGVO.

## 4. Aufbewahrung und Löschung

- Testkonten und zugehörige Daten: bis zur Kontolöschung bzw. spätestens 31.12.2026, soweit keine konkret erforderliche gesetzliche Aufbewahrung oder Rechtsverteidigung entgegensteht.
- Routinemäßige Web-, Anwendungs- und Sicherheitsprotokolle: auf ca. sieben Tage konfiguriert; tatsächliche Rotation sowie abweichende administrative Protokolle prüfen.
- Sicherungen mit Testerdaten: spätestens 31.12.2026 entfernen; Löschungen seit Erstellung einer Sicherung bei Wiederherstellung berücksichtigen. Keine automatische Hetzner-Sicherung eingerichtet. Ein verschlüsselter externer Wiederherstellungspunkt mit erfolgreicher Integritätsprüfung beider SQLite-Datenbanken liegt vor; keine vollständige Wiederherstellung auf einem Ersatzserver getestet.
- Allgemeine Anfragen: Nur erforderliche Angaben dokumentieren und spätestens 30 Tage nach abschließender Bearbeitung löschen, sofern keine gesetzliche Aufbewahrung oder erforderliche Rechtsverteidigung entgegensteht.

## 5. Datenschutzkontakt

Die Testpersonen stammen aus dem persönlichen Umfeld des Projektverantwortlichen. Die Kontaktdaten werden ihnen im Rahmen der persönlichen Einladung vor der Registrierung mitgeteilt. Datenschutzanfragen und Betroffenenrechte können direkt mit dem Verantwortlichen geklärt werden. Ein gesondertes E-Mail-Konto ist nicht vorgesehen.

## 6. Ursprüngliche Prüfpunkte vor externer Freigabe · 13.12.2026

- Rechtsgrundlagen optionaler Profilfunktionen abschließend prüfen; erforderliche Informationen nach Art. 13 in allen drei Sprachen vervollständigen.
- Browser-Speicherung nach § 25 TDDDG zweckbezogen prüfen; Abnahme der Kontotrennung, Löschung und Protokollrotation durchführen.
- Keine echte personenbezogene Finanzinformation im Testbetrieb. Externe Freigabe erst nach Abschluss der offenen Punkte.

## 7. Technischer Nachtrag nach dem Wechsel auf V9

Die Online-Beta wurde technisch bereitgestellt. Die ursprüngliche Freigabe der Kernverarbeitung und die offenen Punkte aus Abschnitt 6 bleiben in ihrem damaligen Umfang bestehen. Diese Ergänzung enthält keine neue rechtliche Freigabe.

| Gegenstand | Beobachtung | Offener Schritt |
|---|---|---|
| Sichtschutz | `budgetflow-dashboard-private` enthält im Sitzungsspeicher des Tabs nur `1` bei aktiver Maskierung. Das Einblenden entfernt den Schlüssel. Die Daten bleiben im Seitenquelltext. | Zweck und Erforderlichkeit nach § 25 TDDDG zusammen mit Themenwahl und Sprachcookie prüfen. |
| Kontentrennung | Die lokalen V9-Browserprüfungen bestätigen unterschiedliche Karten für zwei synthetische Konten. | Aussagen zu produktiven Konten, Löschung und Restdateien gesondert absichern. |
| Profil und Hinweise | Anzeigename und Bild sind freiwillig. Die Hinweise in DE, EN und AR kennzeichnen weiterhin den Entwurfsstand. | Rechtsgrundlagen und Vollständigkeit der Informationen durch den Verantwortlichen prüfen. |
| Wiederherstellung | Vor V9 wurden verschlüsselte Kopien auf dem Server und dem privaten Rechner geprüft. | Alle Kopien einschließlich Übertragungsverzeichnissen bei der Löschplanung berücksichtigen. Rücksicherung und Umgang mit zwischenzeitlichen Löschungen testen. |
| Betriebsdauer | Die bisherige Frist für Testdaten einschließlich Sicherungen bleibt der 31.12.2026 mit den in Abschnitt 4 genannten Ausnahmen. | Tatsächliche Protokollrotation und fristgerechte Löschung nachhalten. Eine mögliche Fortsetzung vorab gesondert bewerten. |

Eine E-Mail-Anmeldung ist bislang nur ein Vorschlag. Vor ihrer Einführung sind Erforderlichkeit, Empfänger, Versanddienst, Speicherfristen und Informationen für bestehende Konten neu zu bewerten.

## 8. Vorschlag zum Abschluss des Betatests

Für die Präsentation bietet sich die lokale Version mit den [drei fiktiven Beispielbuchungen](current/user-guide.md) an. Damit lassen sich Monatswechsel und Sichtschutz zeigen, ohne ein Testkonto oder Daten anderer Personen zu öffnen.

Für den laufenden Test bleibt der dokumentierte Umfang die Planungsgrundlage. Vor einer Ausweitung sollte der Betreiber die offenen Punkte aus Abschnitt 7 bewerten. Für die bestehende Frist empfiehlt sich folgender Ablauf.

1. Vor dem Testende die eingeladenen Personen über den vorgesehenen Zeitpunkt und die Möglichkeit des JSON-Exports informieren.
2. Getrennt erfassen, an welchen Orten Kontodaten, persönliche Datenbanken, Profilbilder und verschlüsselte Sicherungen liegen. Auch die für die Übertragung erzeugten Kopien berücksichtigen. Keine personenbezogenen Listen im Projektarchiv ablegen.
3. Die Durchführung der vorgesehenen Löschung je Speicherort mit Datum und Ergebnis dokumentieren. Begründete Ausnahmen gesondert prüfen und befristen. Bei einer Wiederherstellung sicherstellen, dass bereits gelöschte Konten nicht erneut zugänglich werden.

Dieser Ablauf ist ein Planungsvorschlag. Die Bestätigung durch den Betreiber und die Nachweise der Ausführung stehen aus.

## 9. Einladung, Befragung und KI-gestützte Auswertung

Nach Angaben des Entwicklers wurde außerhalb von BudgetFlow mit Google Apps Script ein Formularablauf eingerichtet. Nach Unterzeichnung der Vertraulichkeitsvereinbarung verschickte eine Funktion automatisch den Link zur Anwendung und einen Einladungscode an die Testperson. Beim Anlegen des BudgetFlow-Kontos prüfte die Anwendung den Code. Die Kontaktdaten für den Versand und die Vereinbarung sind daher getrennt von den pseudonymen Konten und der nachfolgenden Befragung zu betrachten. Welche Felder die Formulare und Versandprotokolle speicherten, wer darauf zugreifen konnte und wann diese Daten entfernt wurden, lässt sich aus dieser Fassung nicht feststellen.

Die Vertraulichkeitsvereinbarung betrifft den Zugang zur geschlossenen Erprobung. Die tatsächlichen Hinweise zur Auswertung der Fragebögen und zum Einsatz von KI sind anhand der dafür verwendeten Unterlagen zu prüfen. Ausgefüllte Vereinbarungen, Versandlisten und gültige Einladungscodes sind im Paket ausgespart.

Zwischen dem 13. und 16.12.2026 gingen über Google Forms sieben Fragebögen ein, fünf auf Arabisch und zwei auf Englisch. Der Export diente der Auswertung von Bedienung, Geräten, ausprobierten Funktionen und Verbesserungsvorschlägen. Sechs Einsendungen gingen vor dem Wechsel auf V9 ein. Die getestete Version lässt sich keiner einzelnen Antwort sicher zuordnen. Der technische Einzelbericht vom 14.12.2026 wurde separat ausgewertet. [Befragung](testing/beta-befragung.md) · [Praxistest](testing/praxistest.md)

Die Auswertung ordnete die Sprachfassungen anhand der Fragenummern ein und fasste Freitexte sinngemäß auf Deutsch zusammen. Der [KI-Nutzungsnachweis](ki-nutzung.md) nennt Unterstützung bei Zuordnung, Häufigkeiten, Mittelwerten, Zusammenfassungen und Diagrammen. Die Abgabe enthält aggregierte Angaben und Zusammenfassungen. Die Originalantworten, Benutzernamen und einzelnen Zeitstempel sind darin ausgespart. Bei sieben Einsendungen können auch seltene Gerätekombinationen oder individuelle Wünsche einer Person aus dem Bekanntenkreis zugeordnet werden. Eine vollständige Anonymisierung des ursprünglichen Exports lässt sich aus der Abgabefassung nicht ableiten.

| Gegenstand | Stand der Dokumentation und offene Klärung |
|---|---|
| Information der Teilnehmenden | Für das Testkonto beschreibt Abschnitt 5 die persönliche Einladung. Welche Hinweise die Befragten vor dem Absenden zu Empfängern, Auswertungszweck, KI-Einsatz und Speicherdauer erhielten, ist mit der damaligen Formularfassung abzugleichen. |
| Datenweitergabe | Zu klären sind die tatsächlich exportierten Felder, der Zugriff auf die Antworten sowie die vor der KI-Auswertung entfernten Merkmale. Aus der Zusammenfassung geht nicht hervor, welche Eingabedaten dem KI-Dienst im Einzelnen vorlagen. |
| Aufbewahrung | Abschnitt 4 nennt den 31.12.2026 für Testkonten und zugehörige Sicherungen. Für Formulardaten, lokale Exporte, Arbeitskopien und Eingaben bei der KI-Auswertung sind Speicherorte, Zugriffe, Löschfristen und erfolgte Löschungen jeweils gesondert zu dokumentieren. |

## 10. Technische Änderungen im Abgabekandidaten v1.0-rc1

**Suche und Simulation.** Die Formulare senden Suchbegriff und simuliertes Sparbudget per POST. Die Simulation verwendet nach einer Änderung für die nächste Weiterleitung das geschützte `TempData`-Cookie. Die Transaktionsliste hält darin pro Browser höchstens den letzten Suchbegriff mit bis zu 256 Zeichen. Eine zufällige Referenz in der URL und die Kontokennung müssen zur gespeicherten Suche passen. So kann die gefilterte Ansicht neu geladen oder in einer anderen Sprache angezeigt werden. Das Entfernen des Suchfilters, das erneute Öffnen der Liste über die Navigation oder das Ende der Cookie-Sitzung löscht den gespeicherten Begriff. Zeitraum, Typ und Kategorie können dort weiterhin sichtbar sein. Die Anwendung begrenzt die Diagnoseausgaben für HTTP-Anfragen und die Verarbeitung der Formularfelder auf Warnungen und Fehler. Die tatsächliche Protokollierung durch den vorgeschalteten Webserver ist gesondert zu prüfen. [Suche](../src/BudgetFlow.Web/Pages/Transactions/Index.cshtml.cs) · [Simulation](../src/BudgetFlow.Web/Pages/Plan/Index.cshtml.cs) · [Protokollierung](../src/BudgetFlow.Web/Program.cs)

**Kontolöschung.** Das Entfernen des Zugangs und das Eintragen eines Löschauftrags in die Kontendatenbank bilden eine Transaktion. Der Auftrag enthält die Konto-ID. Nach dem Speichern versucht der Dienst, Finanzdatenbank, SQLite-Begleitdateien, Profilbild und temporäre Bilddatei zu entfernen. Bei einem Dateifehler bleiben der Auftrag und gegebenenfalls einzelne Dateien erhalten. Im Online-Modus prüft der Hintergrunddienst offene Aufträge beim Start und danach alle fünf Minuten. Bei erfolgreicher Bereinigung entfällt der Eintrag. Dauerhafte Fehler erfordern eine Kontrolle durch den Betreiber. Für Sicherungen gilt der gesonderte Ablauf aus Abschnitt 8. [Löschauftrag](../src/BudgetFlow.Infrastructure/AccountDeletionService.cs) · [Dateibereinigung](../src/BudgetFlow.Infrastructure/AccountCleanup.cs) · [Wiederholung](../src/BudgetFlow.Web/Services/AccountCleanupWorker.cs)

Die Änderungen beziehen sich auf den lokalen Abgabekandidaten. Der [Betriebsnachweis](evolution/production-v9.md) dokumentiert den früheren Stand V9.

## Quellen

- [DSGVO, insbesondere Art. 5, 6, 13, 21, 28 und 44 ff.](https://eur-lex.europa.eu/eli/reg/2016/679/oj/deu)
- [EDSA, Leitlinien 1/2024 zu Art. 6 Abs. 1 lit. f DSGVO](https://www.edpb.europa.eu/documents/guideline/guidelines-12024-on-processing-of-personal-data-based-on-article-61f-gdpr_en)
- [§ 25 TDDDG](https://www.gesetze-im-internet.de/ttdsg/__25.html)

Diese projektbezogene Bewertung ist keine rechtliche Zertifizierung.
