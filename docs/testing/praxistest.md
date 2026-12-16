# Externer Praxistest

**Am 14. Dezember 2026 prüfte eine technisch erfahrene Person die Beta von BudgetFlow.** Der wichtigste Befund betraf die Monatsübersicht. Eine grüne Budgetanzeige konnte den Eindruck vermitteln, es sei noch Geld verfügbar, obwohl die Ausgaben bereits über den Einnahmen lagen.

## Wie geprüft wurde

Der Bericht beschreibt neun Bereiche aus dem Fragebogen. Die Testperson probierte gültige, ungültige und grenzwertige Eingaben aus, prüfte die serverseitige Validierung auch ohne Browserprüfung und verglich die berechneten Beträge mit eigenen Rechnungen. Sie nutzte Deutsch, Englisch und Arabisch, helle und dunkle Darstellung sowie Bildschirmbreiten von 390 und 1.366 Pixeln. Eine vollständige Kombination aller Varianten ist nicht dokumentiert.

| Bereich | Beobachtung im damaligen Test | Seite |
|---|---|---|
| Anmeldung und Registrierung | Nach einem Fehler verschwanden Eingaben. Bei der Anmeldung blieb die Fehlermeldung unabhängig vom angegebenen Konto gleich. | 2–3 |
| Transaktionen | Filter und Summen stimmten. Der englische Dezimalpunkt scheiterte. Ein elfstelliger Eurobetrag störte die Anzeige. | 3–4 |
| Kategorien | Eine eigene Kategorie konnte wie eine übersetzte Standardkategorie heißen. Die Verwechslung führte zu einer falschen Zuordnung. | 4–5 |
| Budgets | Ausgaben wurden korrekt mit dem Limit verglichen. Hinweise bei fehlender Deckung durch Einnahmen und bei zu hohen Kategoriegrenzen fehlten. | 5–7 |
| Auswertungen | Monatsvergleiche und Kategorieanteile stimmten mit der Handrechnung überein. Der Bezugszeitraum des Jahresdurchschnitts blieb unklar. | 7–8 |
| Prognose | Der Mittelwert war rechnerisch korrekt. Er bildete steigende Kosten und geplante Sparbeiträge nicht ab. | 8–9 |
| Sparziele | Die Aufteilung des Sparbudgets war nachvollziehbar. Überschüsse verzerrten den angezeigten Fortschritt. | 9–10 |
| Profil | Der JSON-Export enthielt alle fünf geprüften Datenarten. Foto-Upload und Kontolöschung blieben in diesem Test ungeprüft. | 10–11 |
| Sprachen und Darstellung | Mobile Navigation und arabische Leserichtung funktionierten weitgehend. Bei der arabischen Zeitachse und den Zahlenformaten gab es Unstimmigkeiten. | 11–12 |

## Aussagekraft und Quelle

Im beschriebenen Durchlauf trat kein Absturz auf. Die getesteten ungültigen Beträge und Datumsangaben wurden abgewiesen. HTML in einem Beschreibungsfeld erschien als Text. Daraus lässt sich keine allgemeine Sicherheitsgarantie ableiten. Die Registrierung wurde nur mit ungültiger Einladung geprüft.

**Quelle** · *BudgetFlow test and feedback report*, 14.12.2026, 13 Seiten. Das Dokument nennt keinen eindeutigen Commit. Der Bericht hält ausdrücklich fest, dass die Testperson den Google-Fragebogen bei diesem Durchlauf nicht abgeschickt hat. Der Bericht wird deshalb als eigenständige technische Rückmeldung geführt. Identifizierende Angaben und das Original bleiben außerhalb der Abgabe.

Die [Änderungen](feedback-aenderungen.md) und die [Befragung](beta-befragung.md) sind getrennt dokumentiert.
