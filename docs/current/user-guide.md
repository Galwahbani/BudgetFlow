# BudgetFlow bedienen · v1.0-rc3

## Erste Schritte

Im [lokalen Modus](../../README.md#installation-und-ausführung) öffnet sich die Übersicht ohne Anmeldung. Für die Online-Beta brauchst du eine Einladung, einen Benutzernamen und ein Passwort. Verwende dort nur fiktive Daten. Die Registrierung zeigt die Passwortregeln direkt im Formular. Nach einer abgelehnten Eingabe bleiben Geheimnisse leer. Eine automatische Passwortwiederherstellung gibt es in V9 noch nicht.

## Warum taucht eine Novemberbuchung im Dezember auf?

Probiere in einer leeren lokalen Testdatenbank drei Buchungen aus. Wähle auf der Übersicht Dezember 2026 und öffne das Formular jeweils über das Plus auf der Karte. Prüfe das Datum vor dem Speichern.

| Eingabefolge | Datum | Kategorie | Betrag |
|---|---|---|---:|
| 1 | 01.12.2026 | Gehalt | +1.800,00 € |
| 2 | 08.12.2026 | Lebensmittel | −42,50 € |
| 3 | 29.11.2026 | Freizeit | −12,00 € |

Der Dezember-Saldo beträgt **1.757,50 €**. Auf der Karte steht trotzdem der nachgetragene Kinobesuch vom 29. November an erster Stelle. Sie zeigt bis zu drei zuletzt erfasste Buchungen. Eine Bearbeitung ändert diese Reihenfolge nicht. Tippe auf die Karte, um die vollständige Liste nach Buchungsdatum zu öffnen.

![Dezemberübersicht mit einem Nachtrag vom November und dem Saldoverlauf unmittelbar unter der Karte](images/dashboard-de.png)

Beim Monatswechsel folgen Saldo, Einnahmen, Ausgaben, interaktiver Saldoverlauf, Budgets und Ausgabendiagramm dem gewählten Monat. Die Karte kann daher auch in einem Monat ohne Buchungen Einträge enthalten.

## Warum zeigt ein Budget manchmal mehr Nachkommastellen?

Bei 1.000 € Budget und 999,99 € Ausgaben bleibt ein Cent. Die Anzeige nennt deshalb **99,999 %**. Ein Cent mehr ergibt **100,0 %**, ein weiterer Cent **100,001 %**. Der Balken endet am rechten Rand. Den Betrag der Überschreitung und die Auslastung kannst du weiterhin ablesen. Die Regel gilt für Gesamtbudget und einzelne Kategorien. In der Nähe von 0 % und der Warnschwelle 80 % verwendet die Anzeige dasselbe Verfahren.

## Sichtschutz

Das Auge neben dem Saldo lässt sich auch mit Eingabe- oder Leertaste bedienen. Es verbirgt die Finanzdetails der Übersicht einschließlich Diagrammen. Navigation und Plus bleiben verfügbar. Ein zweiter Druck zeigt die Werte wieder. Bei blockiertem Browserspeicher gilt die Wahl nur für die aktuelle Seite, sonst für den Tab. Die Daten bleiben im Seitenquelltext und auf anderen Seiten zugänglich. Melde dich auf gemeinsam genutzten Geräten ab.

## Weitere Aufgaben

| Ziel | Vorgehen |
|---|---|
| Buchung finden oder korrigieren | **Transaktionen** öffnen, nach Zeitraum oder Kategorie filtern und den Eintrag bearbeiten. Die Kategorie bestimmt Einnahme oder Ausgabe. Beim Bearbeiten stehen nur Kategorien derselben Art zur Wahl. |
| Buchung löschen | Den Eintrag aufklappen und **Löschen** wählen. Datum, Betrag und Beschreibung prüfen. **Abbrechen** führt zur Liste zurück. Erst die zweite Bestätigung entfernt den Eintrag. |
| Eigene Kategorie anlegen | Unter **Kategorien** die Art auswählen. Auch übersetzte Standardnamen derselben Art sind reserviert. |
| Limits vergleichen | Unter **Budgets** Gesamt- und Kategoriegrenzen getrennt setzen. Planungshinweise lassen das Speichern zu. |
| Jahreswerte ansehen | Unter **Auswertungen** zwischen Tabellen und interaktiven Diagrammen wechseln. Ein Monat ohne Buchungen ist als Datenlücke markiert. 0,00 EUR Saldo kann auch bedeuten, dass sich Einnahmen und Ausgaben genau ausgleichen. |
| Prognose verstehen | In jedem der drei abgeschlossenen Vormonate muss mindestens eine Buchung liegen. Die Prognose schätzt die nächsten 3, 6 oder 12 Monate anhand der Durchschnittswerte. |
| Sparbeitrag buchen | Unter **Plan** Anfangsbestand und tatsächliche Beiträge erfassen. Bei 999,99 EUR von 1.000 EUR zeigt der Fortschrittsbalken 99,9 %. Die letzten 0,01 EUR fehlen noch. Ein Beitrag erzeugt keine Ausgabentransaktion. Eine Simulation verändert den Saldo nicht. |

Die Liste übernimmt die letzte Suche mit bis zu 256 Zeichen auch beim Neuladen und beim Wechsel der Sprache. Eine neue Suche ersetzt im selben Browser die vorherige. Über **Alle entfernen** oder den Menüeintrag **Transaktionen** öffnest du die vollständige Liste. Längere Suchbegriffe gelten nur für die unmittelbar angezeigte Ergebnisliste.

Gib Beträge ohne Tausendertrennzeichen mit höchstens zwei Nachkommastellen ein, etwa `42,50` oder `42.50`. Die Währung bleibt EUR. Der Höchstbetrag für neue oder geänderte Einzelwerte beträgt 1.000.000 EUR.

## Online-Profil und Daten

Im Profil kannst du Anzeigenamen, Bild und Passwort ändern. Der Anmeldename bleibt gleich. Der JSON-Export enthält Kategorien, Buchungen, Budgets, Sparziele und Beiträge. Geldwerte sind in Cent angegeben. Bewahre die exportierte Datei geschützt auf.

Eine Kontolöschung lässt sich nicht rückgängig machen. Exportiere benötigte Daten vorher. Bestätige im Profil mit dem aktuellen Passwort und dem Wort **LÖSCHEN**. Dieses Wort gilt in allen drei Sprachen. Falls Dateien übrig bleiben, ist die Anmeldung bereits gesperrt. Die Anwendung versucht die Bereinigung beim Start und alle fünf Minuten erneut. Bei einem entsprechenden Hinweis wende dich an den Betreiber. Eigene Exporte und befristet gespeicherte Sicherungen bleiben gesondert zu behandeln. Siehe [Datenschutz](../datenschutz-interessenabwaegung.md).
