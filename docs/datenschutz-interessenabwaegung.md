# BudgetFlow – Interessenabwägung und Datenschutzentscheidungen

**Ursprüngliche Bewertung vom 13.12.2026 · Technischer Nachtrag vom 16.12.2026 in Abschnitt 7**

**Verantwortlicher:** Ghaleb Al-Wahbani

**Geltungsbereich:** freiwilliger, einladungsgeschützter Online-Betatest des studentischen Softwareprojekts BudgetFlow.

**Status:** Kernverarbeitung vom Verantwortlichen am 13.12.2026 gebilligt; offene Prüfpunkte vor externer Freigabe.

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

## 6. Vor externer Freigabe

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

## Quellen

- [DSGVO, insbesondere Art. 5, 6, 13, 21, 28 und 44 ff.](https://eur-lex.europa.eu/eli/reg/2016/679/oj/deu)
- [EDSA, Leitlinien 1/2024 zu Art. 6 Abs. 1 lit. f DSGVO](https://www.edpb.europa.eu/documents/guideline/guidelines-12024-on-processing-of-personal-data-based-on-article-61f-gdpr_en)
- [§ 25 TDDDG](https://www.gesetze-im-internet.de/ttdsg/__25.html)

Diese projektbezogene Bewertung ist keine rechtliche Zertifizierung.
