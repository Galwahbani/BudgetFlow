# Was ich bei der Entwicklung von BudgetFlow gelernt habe

**Ghaleb Al-Wahbani · Wirtschaftsinformatik · Hochschule Flensburg**

Software Engineering · Wintersemester 2026/27 · 16.12.2026

## Mit einem überschaubaren Haushaltsbuch anfangen

Wenn ich heute den Projektordner öffne, verstehe ich, warum jemand bei der Menge an Dateien fragt, wie ein Student das alles allein geschafft haben soll. Ich habe viel mit ChatGPT und später mit Codex gearbeitet. Die Idee für BudgetFlow hatte ich selbst. KI hat mir geholfen, daraus eine funktionierende Anwendung zu entwickeln. Dazu gehörten auch große Teile des Codes, der Tests und der Dokumentation.

Am Anfang hatte ich erst eine Vorstellung davon, wie mein Haushaltsbuch aussehen sollte. Am 26. November habe ich den Umfang auf eine Person, einen lokalen Rechner, Deutsch und Euro begrenzt. Als die erste Struktur stand, fielen mir immer mehr Dinge ein, die ich gerne ergänzen wollte. Bei einer Anmeldung hätte ich mich gleich zu Beginn auch darum kümmern müssen, welche Person welche Buchungen sehen darf. Die getrennten Konten wurden für mich wichtig, als ich anderen die Möglichkeit geben wollte, BudgetFlow online auszuprobieren.

## Wo ich einen Vorschlag korrigiert habe

Für die [Startseite](evolution/dashboard-v9.md) wollte ich eine kleine Karte mit den neuesten Buchungen und einem Plus für eine neue Buchung. Im ersten Vorschlag fehlte mir der Platz für den interaktiven Saldoverlauf. In meinem ursprünglichen Auftrag hatte ich beschrieben, was hinzukommen sollte. Dass der Verlauf direkt darunter erhalten bleiben sollte, hatte ich offengelassen. Also habe ich die Vorgabe präzisiert. Drei Buchungen reichen aus, die Karte öffnet die vollständige Liste und unter der Karte bleibt das Diagramm bedienbar.

Auch „neueste Buchung“ kann zweierlei bedeuten. Wenn ich im Dezember einen Kinobesuch aus dem November nachtrage, möchte ich sofort sehen, dass die Eingabe gespeichert wurde. Mein Dezember-Saldo darf sich dadurch nicht ändern. Im [Bedienbeispiel](current/user-guide.md) bleibt er bei 1.757,50 €. Die Sortierung im Quellcode wurde mit KI umgesetzt. Mein Anteil war, das gewünschte Verhalten festzulegen und den unvollständigen Vorschlag zu korrigieren.

## Was ich beim Testen gelernt habe

Ich habe auf meinem Mac gelernt, Builds und Tests über das Terminal auszuführen und auch fehlgeschlagene Läufe zur Fehlersuche zu nutzen. Einige Probleme fielen mir schon beim Ausprobieren auf. Am 5. Dezember konnte ich die Notizen im dunklen Modus schlecht lesen. Später fiel mir auf, dass unterschiedliche Budgetkategorien dasselbe Symbol zeigten. Bei der Anmeldung fragte ich nach, ob eine Fehlermeldung am betroffenen Feld steht und welche richtigen Eingaben man noch einmal machen muss.

Am 6. Dezember wollte ich zuerst die 67 Akzeptanzkriterien mit einer getrennten Datenbank prüfen lassen. Der [Abnahmebericht](testing/acceptance-tests.md) unterscheidet 65 manuell geprüfte Kriterien und zwei Prüfungen im Integrationsprojekt. Gerade die Monatsauswahl ist mir als Beispiel wichtig. Die Startseite zeigte den aktuellen Monat korrekt an. Erst beim Ausprobieren wurde deutlich, wie umständlich es war, für einen anderen Monat in die Auswertungen wechseln zu müssen.

Als am 15. Dezember Rückmeldungen aus der Beta vorlagen, wollte ich zunächst die Probleme verstehen. Eine englische Betragseingabe wie `12.50` muss funktionieren. Bei einem Budget über den bisher erfassten Einnahmen ist die Entscheidung schwieriger. Ich möchte den Monat auch dann planen können, wenn ich mein Gehalt noch nicht eingetragen habe. Deshalb habe ich hier einen Hinweis befürwortet. Eine Sperre hätte diesen Ablauf verhindert.

## Wie die Testpersonen zur App kamen

Das Hosting auf einem Server ging über das hinaus, was der Professor nach meinem Verständnis verlangt hatte. Ich führte vorbereitete Schritte für die Bereitstellung aus und überprüfte Rückmeldungen zu Sicherung, Prüfsummen und Betrieb. Bei der Übergabe an Codex wollte ich die bisherigen Entscheidungen und offenen Aufgaben erhalten. Zugangsdaten und Sicherungen sollten dabei außerhalb des Chats bleiben.

Für die Organisation der Tests habe ich mich in Google Apps Script eingearbeitet. Ich habe Formulare erstellt und eine Funktion eingerichtet, die nach der Unterzeichnung der Vertraulichkeitsvereinbarung automatisch den Einladungslink und den Code verschickt. Erst als dieser Ablauf und die Registrierung zusammenspielten, konnten die Testpersonen anfangen. Für ein Video habe ich den Ablauf in der Anwendung mit Python und Playwright aufgenommen und KI-Werkzeuge für einen gesprochenen Kommentar kennengelernt.

## Was ich beim nächsten Projekt anders machen würde

Bei einer Änderung wie der Buchungskarte würde ich gleich aufschreiben, was bestehen bleiben muss. Dazu würde ich vor der Umsetzung ein Gegenbeispiel festhalten, etwa die Novemberbuchung im Dezember. Dann kann ich an konkreten Zahlen prüfen, ob der Vorschlag zu meiner Idee passt.

Auch bei den Rückmeldungen würde ich von Anfang an die getestete Version festhalten. Die [sieben Fragebögen](testing/beta-befragung.md) enthalten nützliche Hinweise, lassen sich aber heute keinem einheitlichen Softwarestand zuordnen. Damit kann ich aus ihnen allein nicht ableiten, ob eine spätere Korrektur das Problem für die Testpersonen tatsächlich gelöst hat.

Für mich war BudgetFlow auch eine Übung im Projektmanagement. Ich musste entscheiden, welche Ideen in die nächste Version gehören, wann ich mit neuen Funktionen aufhöre und wie ich die Ergebnisse prüfe. Gerade weil KI sehr schnell einen umfangreichen Vorschlag liefern kann, ist diese Entscheidung für mich wichtig geworden.

*Grundlage sind meine englische Schilderung und die von mir nachgereichten Beispiele. Codex hat den deutschen Text formuliert, die Beispiele mit den Unterlagen verknüpft und daraus die Vorschläge für ein nächstes Projekt abgeleitet. Die [sechs Entscheidungen](eigenleistung.md) und der [KI-Nutzungsnachweis](ki-nutzung.md) ordnen die Beiträge zu.*
