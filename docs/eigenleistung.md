# Eigenleistung und kritische Auseinandersetzung mit KI-Vorschlägen

**Ghaleb Al-Wahbani · BudgetFlow · Software Engineering · v1.0-rc2**

Die folgenden sechs Entscheidungen beruhen auf meiner rückblickenden Schilderung. Codex hat sie auf Deutsch ausgearbeitet und mit den Projektunterlagen abgeglichen. Die verlinkten Dateien zeigen, welche Anforderungen, Lösungen und Prüfungen daraus hervorgingen. Die Aufteilung der Arbeit zwischen mir, ChatGPT und Codex beschreibt der [KI-Nutzungsnachweis](ki-nutzung.md).

## Ausgangspunkt · 26. November

Ich habe den ersten Entwurf auf ein lokales Haushaltsbuch für eine Person begrenzt. Buchungen, Kategorien, Budgets und Auswertungen sollten zunächst auf Deutsch und in Euro funktionieren. Dadurch konnte ich die Berechnungen prüfen, bevor Fragen zur Anmeldung und zur Trennung mehrerer Konten hinzukamen. Bankschnittstellen, Online-Zahlungen und eine Synchronisation zwischen Geräten gehörten nicht zum ersten Entwurf. Die [ursprünglichen Randbedingungen CON-08 bis CON-11](requirements/constraints.md) und die [späteren Anforderungen](current/requirements.md) zeigen, wie sich der Umfang mit der mehrsprachigen Online-Beta verändert hat.

## 1. Welche Rückmeldungen rechtfertigen eine Änderung?

Am 15. Dezember bat ich ausdrücklich darum, den externen Testbericht zunächst ohne Eingriffe in die Anwendung auszuwerten. Ich wollte die Beobachtungen mit den Anforderungen vergleichen und erst danach entscheiden, welche Änderungen ich zur Umsetzung und anschließenden Prüfung freigebe. ChatGPT ordnete die Befunde ein und erstellte Änderungs- und Testskripte. Ich führte die Skripte lokal aus und meldete auch fehlgeschlagene Läufe zurück.

Die [Änderungsanalyse](change-request.md) zeigt den Unterschied an zwei Fällen. Die App lehnte Beträge mit englischem Dezimalpunkt ab. Ich stimmte der Korrektur zu. Der [Test zur Betragseingabe](../tests/BudgetFlow.UnitTests/MoneyInputTests.cs) erwartet für `12.50` und `12,50` jeweils 1.250 Cent. Eine Trendprognose hätte die vereinbarte Berechnungsregel verändert. Diese Erweiterung blieb offen.

## 2. Wie lässt sich eine unzulässige Eingabe prüfen?

Am 6. Dezember gab ich der Prüfung aller 67 Akzeptanzkriterien Vorrang vor weiteren Funktionen. Ich verlangte dafür eine getrennte Datenbank mit fiktiven Buchungen. Der [damalige Abnahmebericht](testing/acceptance-tests.md) weist 65 Kriterien durch manuelle Prüfungen und zwei durch gezielte Integrationstests nach.

Bei **AC-01-03 und AC-02-03** reicht ein Blick auf die Auswahlliste im Formular nicht aus. Auch der Anwendungsdienst muss eine Einnahme mit Ausgabenkategorie und den umgekehrten Fall ablehnen. Der [parametrisierte Test](../tests/BudgetFlow.IntegrationTests/TransactionServiceTests.cs) prüft beide Kombinationen und kontrolliert, dass keine Buchung gespeichert wurde. Die manuelle Prüfung brachte eine andere Erkenntnis. Auf der Startseite ließ sich damals nur der aktuelle Monat betrachten. Die ergänzte Monatsauswahl wurde als Verbesserung UI-V01 separat nachgeprüft.

## 3. Was muss auf der Startseite erhalten bleiben?

Im ersten KI-Vorschlag für die neue Buchungskarte fehlte mir der Platz für den interaktiven Saldoverlauf. Ich präzisierte meine Vorgabe für V9. Die Karte sollte die letzten drei erfassten Buchungen zeigen und zur Liste führen. Das Plus sollte das Eingabeformular öffnen. Direkt unter der Karte wollte ich den bisherigen Verlauf weiter bedienen können. Der [Browsertest](../tests/browser/dashboard.py) prüft beide Navigationswege, die Position des Diagramms und seine Bedienung mit der Tastatur.

**Technische Einordnung im Rückblick.** Die [Implementierung](../src/BudgetFlow.Infrastructure/TransactionRepository.cs) verwendet die automatisch vergebene ID als Näherung für die Erfassungsreihenfolge. Die KI setzte die Abfrage um. Eine Sortierung nach Buchungsdatum würde einen gerade nachgetragenen Einkauf aus dem Vormonat nach hinten verschieben. Der [Integrationstest](../tests/BudgetFlow.IntegrationTests/TransactionServiceTests.cs) legt drei Buchungen im Dezember an, ergänzt als vierte eine Novemberbuchung und ändert dann die erste. Für die Karte liefert der Dienst die Einträge 4, 3 und 2. In der nach Datum sortierten Liste steht Eintrag 4 am Ende. Für eine andere Anforderung wie „zuletzt bearbeitet“ müsste die Anwendung Änderungen gesondert erfassen. Die ID allein gibt darüber keine Auskunft. Die [Gegenproben in RC2](testing/gegenproben.md) zeigen, welchen Unterschied die Sortierung im konkreten Test macht.

Auch vor V9 hatte ich einzelne Darstellungen hinterfragt. Am 9. Dezember betraf das die Kategoriesymbole und die flach wirkenden Linien im Bericht. Am 13. Dezember fragte ich nach dem zuvor vereinbarten Symbol für die arabische Sprachauswahl. Am 15. Dezember prüfte ich mit Blick auf die Anmeldeformulare, wo Fehler erscheinen und welche Eingaben erhalten bleiben sollen. Diese Beobachtungen stammen aus meiner Rückschau. Für die spätere Entscheidung zu Benutzername, Passwort und Einladungscode gibt es zusätzlich einen [dokumentierten Abgleich](testing/feedback-aenderungen.md).

## 4. Wann ist eine Warnung sinnvoller als eine Sperre?

Ich befürwortete einen Hinweis, wenn das geplante Budget die bisher erfassten Einnahmen übersteigt. Wer sein Gehalt erst später einträgt, soll den Monat trotzdem planen können. Im [Rechenbeispiel](testing/feedback-aenderungen.md) bleiben bei 3.500 € Budget und 3.000 € Ausgaben noch 500 € Spielraum. Bei 250 € Einnahmen beträgt der Monatssaldo gleichzeitig −2.750 €. Der [Integrationstest aus RC1](../tests/BudgetFlow.IntegrationTests/BudgetServiceTests.cs) prüft nach erneutem Laden auch die Planungslücke von 3.250 €.

Bei den Sparzielen war mir wichtig, dass alle Einzahlungen erhalten bleiben. Bei einem Ziel von 100 € und einem Guthaben von 130 € beträgt die Deckung 100 %, der Überschuss 30 €. Auch beim Sprachwechsel zählt die fachliche Bedeutung. „Groceries“ bezeichnet dieselbe Standardkategorie wie „Lebensmittel“. Die [Integrationstests](../tests/BudgetFlow.IntegrationTests/BetaAdjustmentTests.cs) prüfen den Erhalt der 130 € und die Ablehnung doppelter Kategorienamen beim Anlegen und Umbenennen. Die Berechnungen und Testimplementierungen entstanden mit KI-Unterstützung.

## 5. Wie habe ich den Versionswechsel abgesichert?

Ich führte die vorbereiteten Schritte für den Versionswechsel aus, verglich Prüfsummen und kontrollierte die Rückmeldungen zum Betrieb. Für V8 (`48d29a0`) verzeichnet die separate Arbeitsübergabe sieben erfolgreiche Datenbankprüfungen, sechs registrierte Konten, keine automatischen Neustarts im Beobachtungszeitraum und eine erfolgreiche externe TLS-Prüfung. Diese Übergabe liegt außerhalb des Pakets. Der [ältere Bericht](evolution/beta-2026-12-15.md) nennt ebenfalls sieben Prüfungen für den Vorgänger `020cf00`.

Für V9 verlangte ich eine verschlüsselte Sicherung und eine Rückkehrmöglichkeit. Die KI bereitete das Skript für die einzelnen Prüfungen vor. Ich führte es auf dem Mac aus. Erst nach dem Abgleich der Prüfsumme der Sicherung auf dem Mac begann der Wechsel. Die frühere Version blieb für eine Rückkehr erhalten. Der [Betriebsnachweis V9](evolution/production-v9.md) hält auch die Grenze fest. Eine vollständige Wiederherstellung aus der Sicherung steht aus. Die [Prüfung von RC2](testing/rc2.md) erfolgte lokal.

## 6. Welche Informationen dürfen weitergegeben werden?

Beim Wechsel zu Codex wollte ich frühere Entscheidungen und offene Aufgaben erhalten. Für die Übergabe bat ich um Skriptnamen oder bereinigte Ablaufbeschreibungen. Schlüssel, Passwörter, Einladungscodes, Konfigurationsinhalte und Sicherungen sollten außerhalb des Chats bleiben.

Für die Startseite verlangte ich außerdem das Augensymbol gegen unbeabsichtigtes Mitlesen. Der [Sichtschutz EV-11](evolution/dashboard-v9.md) blendet Beträge im aktuellen Tab aus. Die Werte bleiben im ausgelieferten Dokument. Wer auf welche Daten zugreifen darf, muss die Anwendung davon unabhängig prüfen. Der [Browsertest mit zwei fiktiven Konten](../tests/browser/dashboard.py) kontrolliert deshalb zusätzlich, dass die Buchung des ersten Kontos im ausgelieferten Inhalt des zweiten fehlt.

[Persönliche Reflexion](reflexion.md) · [Anforderungen und Prüfungen](traceability.md)
