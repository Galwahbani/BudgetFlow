# Meine Erfahrungen mit BudgetFlow

**Ghaleb Al-Wahbani** · Wirtschaftsinformatik · Hochschule Flensburg

Software Engineering · Wintersemester 2026/27 · 16.12.2026

## Vom Haushaltsbuch zu überprüfbaren Anforderungen · v0.1

„Wie viel habe ich diesen Monat noch übrig?“ Mit BudgetFlow wollte ich diese scheinbar einfache Frage beantworten. Schon bei der Planung musste ich genauer werden. Wenn ich 1.800 Euro einnehme, 1.200 Euro ausgebe und mir ein Ausgabenlimit von 1.500 Euro setze, beträgt mein Saldo 600 Euro. Von meinem Budget bleiben aber nur 300 Euro übrig. Beide Zahlen stimmen. Auf der Startseite muss erkennbar sein, welche davon gemeint ist.

An solchen Beispielen wurde mir klar, wozu ich [Geschäftsregeln](requirements/functional-requirements.md) und Akzeptanzkriterien brauche. „Budget anzeigen“ lässt noch ziemlich viel offen. Mit den drei Beträgen kann ich dagegen selbst nachrechnen, was die Anwendung anzeigen soll.

Die [Priorisierung nach MoSCoW](requirements/prioritization.md) half mir, den Umfang des Einzelprojekts zu begrenzen. Das Haushaltsbuch sollte zunächst lokal ohne Konto funktionieren. Der CSV-Export und wiederkehrende Buchungen blieben zunächst außen vor. Wiederkehrende Zahlungen werfen schon bei der Terminwahl eine Frage auf. Was passiert in einem kürzeren Monat mit einer Zahlung, die für den 31. vorgesehen ist?

## Warum vier Projekte für eine kleine Anwendung? · v0.2

Für ein Haushaltsbuch wirken vier .NET-Projekte auf den ersten Blick aufwendig. Schon um eine Buchung vom Formular bis zur Datenbank zu verfolgen, muss ich mehrere Dateien öffnen. Den Vorteil der [Aufteilung](architecture/adr/ADR-01-architectural-style.md) sehe ich besonders beim Rechnen. Ob im Beispiel 300 Euro Budget übrig bleiben, lässt sich unabhängig davon prüfen, wie die Seite aussieht oder wo die Buchungen gespeichert sind.

Für den lokalen Betrieb passte [SQLite](architecture/adr/ADR-02-persistence.md) gut. Es war kein eigener Datenbankserver nötig und die Beziehungen zwischen Kategorien, Buchungen und Budgets ließen sich direkt abbilden. Bei Geldbeträgen fand ich die Entscheidung für ganze Cent besonders hilfreich. Aus 12,50 Euro werden beim Speichern 1.250 Cent. Wie derselbe Wert eingegeben und angezeigt wird, wurde später bei der Mehrsprachigkeit noch einmal wichtig.

## Umsetzung und erste Tests · v0.3

Während der Umsetzung wollte ich die bisherigen Auswertungen um eine Finanzprognose ergänzen. Die [Berechnung](../src/BudgetFlow.Domain/ForecastCalculator.cs) verwendet die drei abgeschlossenen Vormonate und schätzt daraus die Entwicklung für drei, sechs oder zwölf Monate. Ein Grenzfall erklärt die Berechnung besser als ein Diagramm mit gleichmäßigen Einnahmen. Was passiert, wenn in einem der drei Monate keine Buchung vorhanden ist?

Ein leerer Monat kann bedeuten, dass jemand seine Ausgaben noch nicht eingetragen hat. Würde dieser Monat mit null Euro in den Durchschnitt eingehen, sähe die Prognose womöglich zu günstig aus. BudgetFlow zeigt in diesem Fall keine Schätzung an. Für mich gehört diese Einschränkung genauso zur Funktion wie die Formel selbst.

Bei den ersten [Unit-Tests](testing/unit-tests.md) ließ sich die Berechnung mit vorgegebenen Werten prüfen. Für die Frage, ob nach dem Speichern und erneuten Laden noch die richtigen Beträge zu den richtigen Kategorien gehören, brauchte es zusätzlich [Tests mit SQLite](testing/integration-tests.md). Durch [GitHub Actions](testing/continuous-integration.md) liefen beide Testgruppen auch bei späteren Änderungen wieder. Das war für mich besonders hilfreich, als sich der Umfang des Projekts vergrößerte.

## Was bei der Bedienung auffiel · nach v0.3

Mit dem neuen Erscheinungsbild „Ocean Blue“ rückte die Übersicht stärker in den Mittelpunkt. Bei der [manuellen Abnahme](testing/acceptance-tests.md) fiel auf, dass die Startseite nur den aktuellen Monat zeigte. Frühere Monate konnte man bereits unter „Auswertungen“ aufrufen. Wer am Monatsanfang noch einmal den Vormonat prüfen wollte, musste dafür die Seite wechseln. Die Monatsauswahl direkt auf der Startseite war eine kleine Änderung, die diesen Umweg ersparte.

Bei derselben Abnahme war für einen anderen Fall ein Integrationstest sinnvoller. Was passiert, wenn eine Einnahme einer Ausgabenkategorie zugeordnet wird oder umgekehrt? Der Test prüfte beide Richtungen und bestätigte, dass keine ungültige Buchung gespeichert wurde. Für die Monatsauswahl brauchte ich den Blick auf die Bedienung, für die Zuordnung den Blick in die Datenbank.

## Sparziele, Sprachen und Online-Beta · bis V7

Durch die Sparplanung kam eine weitere Bedeutung von „übrig“ hinzu. Wenn ich 50 Euro für ein Sparziel zurücklege, möchte ich den Fortschritt sehen. Würde daraus automatisch eine Ausgabe entstehen, würde sich auch mein Monatssaldo ändern. Deshalb werden Sparbeiträge getrennt erfasst. Bei einem Ziel von 100 Euro und Beiträgen von 130 Euro soll außerdem sichtbar bleiben, dass ich 30 Euro über dem Ziel liege.

Mit der Online-Beta stellte sich eine Frage, die für die lokale Version kaum eine Rolle gespielt hatte. Wie lässt sich prüfen, dass jeder nur seine eigenen Buchungen sieht? BudgetFlow verwendet dafür eine eigene Finanzdatenbank je Konto. Im [Online-Test von V6](traceability.md) ließ sich mit zwei fiktiven Konten prüfen, ob die Daten getrennt blieben. Mit nur einem Konto wäre eine Verwechslung leicht unbemerkt geblieben.

Trotz der 67 erfüllten Akzeptanzkriterien der lokalen Version gab es später [Rückmeldungen aus der Beta](change-request.md). So konnte die englische Oberfläche die Eingabe `12.50` ablehnen. Die lokalen Prüfungen in V5 und die [Tests der Betragseingabe](../tests/BudgetFlow.UnitTests/MoneyInputTests.cs) zeigen, welche Beispiele ich künftig schon bei der Planung einer weiteren Sprache berücksichtigen würde. Die Eingaben `12,50`, `12.50` und `١٢٫٥٠` müssen alle dieselben 1.250 Cent ergeben. Gerade bei Arabisch kommt zur Schreibrichtung noch die Frage hinzu, welche Ziffern und Trennzeichen jemand verwendet.

## Registrierung und Anmeldung · V8

Bei der Registrierung möchte ich direkt am Feld sehen, welche Passwortregel noch fehlt. Bei der Anmeldung könnte eine ebenso genaue Meldung verraten, ob ein Benutzername vergeben ist. Deshalb gibt BudgetFlow bei der Registrierung konkrete Hinweise und hält die Rückmeldung bei einer abgelehnten Anmeldung allgemein. An diesem Unterschied habe ich gelernt, bei Fehlermeldungen auch zu überlegen, welche Informationen eine fremde Person daraus gewinnen könnte.

## Zurück zur Monatsübersicht · V9

Für die Startseite wollte ich die drei zuletzt erfassten Buchungen, einen direkten Einstieg ins Formular und ein Auge zum Ausblenden der Beträge. Der interaktive Saldoverlauf sollte direkt unter der neuen Karte erhalten bleiben.

Damit wurde die frühere Monatsauswahl wieder interessant. Wenn ich im Dezember einen Kinobesuch aus dem November nachtrage, möchte ich den Eintrag sofort auf der Karte sehen. Der Dezember-Saldo muss trotzdem gleich bleiben. Ein [Integrationstest](../tests/BudgetFlow.IntegrationTests/TransactionServiceTests.cs) prüft, wie sich die Reihenfolge auf der Karte von der Liste nach Buchungsdatum unterscheidet. Das [Bedienbeispiel](current/user-guide.md) zeigt beide Monatsbezüge.

## Wie ich mit Unterstützung und Fehlern umgegangen bin

Ich habe generative KI für Entwürfe, Quellcode, Tests und Dokumentation eingesetzt. Bei V9 gab ich das gewünschte Verhalten der Übersicht und die Bedingungen für die Bereitstellung vor. Die Änderungen an der Arbeitskopie und die Testläufe erfolgten weitgehend automatisiert. Die Aufgabenverteilung ist im [Nutzungsnachweis](ki-nutzung.md) beschrieben.

Das Korrekturskript V3 ging von einem gemeinsamen Übersetzungsschlüssel für „Sonstige“ aus. Das Skript brach vor der Änderung ab. Die korrigierte Fassung V4 berücksichtigte die beiden vorhandenen Schlüssel für Einnahmen und Ausgaben.

Beim Übertragen von V9 scheiterte auf meinem Mac ein vorgeschlagener Befehl, weil das benötigte Werkzeug fehlte. Ich habe das Paket schließlich heruntergeladen und die vorbereiteten Prüfungen von meinem Mac aus gestartet. Aus beiden Situationen nehme ich mit, die Voraussetzungen eines Vorschlags zuerst an einer konkreten Datei oder in der tatsächlichen Umgebung zu prüfen.

## Was ich beim nächsten Projekt anders machen würde

Ich würde zu jeder größeren Änderung früh ein kleines Rechen- oder Bedienbeispiel festhalten und es bei der Abnahme wieder aufgreifen. Die Frage vom Anfang eignet sich dafür bis heute. Selbst wenn sich das Design oder die Sprache ändert, müssen im Beispiel weiterhin 600 Euro Saldo und 300 Euro Restbudget herauskommen.

Auch die Übergabe würde ich direkt nach jeder Bereitstellung aktualisieren. V9 lief bereits auf dem Server, während die alte Übergabe das Dashboard noch als offene Aufgabe aufführte. Vor dem [Wechsel von V8 auf V9](evolution/production-v9.md) war mir wichtig, dass eine verschlüsselte Sicherung erstellt wird und die vorherige Version verfügbar bleibt. Eine vollständige Wiederherstellung steht noch aus. Für diese Probe würde ich beim nächsten Mal schon vor dem ersten Online-Test Zeit einplanen.
