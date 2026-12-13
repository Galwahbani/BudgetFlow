# BudgetFlow – Interessenabwägung und Datenschutzentscheidungen

**Stand:** 13.12.2026  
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
- Allgemeine E-Mail-Anfragen: spätestens 30 Tage nach abschließender Bearbeitung aus den vom Verantwortlichen kontrollierten Ablagen (einschließlich gesendeter Nachrichten und Papierkorb) entfernen. Manuelles Verfahren, nicht automatisiert. Bei rechtlich erforderlicher Dokumentation nur notwendige Angaben zweckgebunden länger speichern und die Frist begründen. Aufbewahrung durch Google ist hiervon zu unterscheiden.

## 5. Datenschutzkontakt und offene Anbieterprüfung

Vorgesehener Kontakt: asesvalley@gmail.com (Gmail-Verbraucherkonto). Die Anwendung nutzt keinen E-Mail-Versand zur Registrierung oder Anmeldung. Google stellt für Verbraucher-Gmail keinen Auftragsverarbeitungsvertrag bereit. Die reine Übermittlung von Nachrichten und die darüber hinausgehende Speicherung/Verarbeitung von Mailbox-Inhalten müssen hinsichtlich der Rollen nach Art. 4, 28 DSGVO getrennt betrachtet werden. Die Auswahl des bestehenden Kontos ersetzt diese Prüfung nicht. Google beschreibt mögliche weltweite Verarbeitung sowie Angemessenheitsbeschlüsse, EU-US Data Privacy Framework und Standardvertragsklauseln. Die konkrete Anwendbarkeit für den vorgesehenen Einsatz muss vor externer Freigabe geklärt werden. Keine Passwörter, echten Finanzdaten oder Ausweiskopien per gewöhnlicher E-Mail anfordern; bei Bedarf einen geeigneten sicheren Kommunikationsweg vorsehen. Betroffenenrechte dürfen dadurch nicht eingeschränkt werden.

## 6. Vor externer Freigabe

- Anbieterrolle, ggf. Vertrag nach Art. 28 und Übermittlungsgrundlagen nach Kapitel V DSGVO klären; bei Bedarf geeigneten alternativen Kontakt wählen.
- Rechtsgrundlagen optionaler Profilfunktionen und E-Mail-Kommunikation abschließend prüfen; erforderliche Informationen nach Art. 13 in allen drei Sprachen vervollständigen.
- Browser-Speicherung nach § 25 TDDDG zweckbezogen prüfen; Abnahme der Kontotrennung, Löschung und Protokollrotation durchführen.
- Keine echte personenbezogene Finanzinformation im Testbetrieb. Externe Freigabe erst nach Abschluss der offenen Punkte.

## Quellen

- [DSGVO, insbesondere Art. 5, 6, 13, 21, 28 und 44 ff.](https://eur-lex.europa.eu/eli/reg/2016/679/oj/deu)
- [EDSA, Leitlinien 1/2024 zu Art. 6 Abs. 1 lit. f DSGVO](https://www.edpb.europa.eu/documents/guideline/guidelines-12024-on-processing-of-personal-data-based-on-article-61f-gdpr_en)
- [Google Privacy Help Center – kein AVV für Verbraucher-Gmail](https://support.google.com/policies/answer/9581826?hl=en)
- [Google-Datenschutzerklärung](https://policies.google.com/privacy?hl=de)
- [Google – Rechtsgrundlagen internationaler Datenübermittlungen](https://policies.google.com/privacy/frameworks?hl=de)
- [§ 25 TDDDG](https://www.gesetze-im-internet.de/ttdsg/__25.html)

Diese projektbezogene Bewertung ist keine rechtliche Zertifizierung.
