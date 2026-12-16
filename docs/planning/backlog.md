# Offene Produktentscheidungen

Die Liste enthält Vorschläge ohne feste Versionszusage. Der [bestätigte Stand](../current/requirements.md) bleibt die Vergleichsbasis.

| Thema | Nutzen | Vor einer Umsetzung zu klären |
|---|---|---|
| E-Mail-Anmeldung und Passwortwiederherstellung | Zugang nach Passwortverlust wiedererlangen | Erforderlichkeit der Adresse im studentischen Test, zulässiger Versand, laufende Kosten und Datenschutz. Bestehende Konten behalten ID und Daten. Bestätigung und Wiederherstellung benötigen befristete Links und Schutz vor Missbrauch. |
| Zusätzlicher Anmeldefaktor | Schutz bei gestohlenem Passwort | Einrichtung, Ersatzcodes und Verfahren bei Geräteverlust |
| Wiederkehrende Buchungen (REQ-12) | Weniger manuelle Eingaben | Fälligkeit am Monatsende, Änderungen einer Serie, Vermeidung von Duplikaten |
| CSV-Export (REQ-11) und möglicher Import | Weiterverarbeitung in Tabellenprogrammen | Abgrenzung zum bestehenden JSON-Export, Sprachformate, Duplikate und sichere Zellinhalte |
| Währungswahl | Beträge in der gewünschten Währung erfassen | [Eine Rückmeldung](../testing/beta-befragung.md) nennt Jemen-Rial und US-Dollar. Vorab feste Kontowährung und echte Umrechnung unterscheiden. Vorhandene Eurobeträge dürfen nicht durch einen reinen Wechsel des Währungssymbols umgedeutet werden. |
| Prognose und Planung | Alternative Annahmen vergleichen | Nachvollziehbarkeit der Schätzung und Trennung von simulierten und tatsächlich gebuchten Beträgen |
| Barrierefreiheit und Sprache | Kontolöschung und Tastaturbedienung vereinfachen | Bestätigungswort in allen Sprachen verständlich gestalten und bestehende Schutzschritte beibehalten. Tastatur und Screenreader mit RTL prüfen. |

Vor einer Erweiterung sind die offenen Betriebsprüfungen im [V9-Bericht](../evolution/production-v9.md) zu berücksichtigen.
