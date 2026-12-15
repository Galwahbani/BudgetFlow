# Stakeholder und Nutzerrollen

> Dieses Dokument beschreibt die ursprüngliche akademische Basis bzw. den damaligen Entwurfsstand. Ergänzungen und die Abgrenzung des optionalen Online-Betabetriebs siehe [Evolutionsbericht (15.12.2026)](../evolution/beta-2026-12-15.md). Historische Anforderungen und Nachweise bleiben erhalten.

## 1. Stakeholder

Stakeholder sind Personen oder Gruppen, die ein Interesse
am System oder an dessen Entwicklung haben.

| ID | Stakeholder | Interessen und Erwartungen |
|---|---|---|
| SH-01 | Endnutzer | Einfache Finanzverwaltung, korrekte Auswertungen, Datenschutz und Budgetkontrolle |
| SH-02 | Entwickler | Wartbarkeit, verständliche Architektur, Testbarkeit und überschaubarer Entwicklungsaufwand |
| SH-03 | Dozent | Erfüllung der Projektaufgabe, konsistente Artefakte, Nachvollziehbarkeit und Anwendung der Kursmethoden |

## 2. Nutzerrollen

### ROLE-01 – Privater Nutzer

Der private Nutzer ist der einzige direkte Akteur
der Anwendung.

Er kann:

- Einnahmen und Ausgaben erfassen,
- Transaktionen bearbeiten und löschen,
- Kategorien verwalten,
- monatliche Budgets festlegen,
- Finanzübersichten und Budgetauswertungen betrachten.

Eine Registrierung oder Anmeldung ist nicht vorgesehen.

Der Entwickler und der Dozent sind Stakeholder,
aber keine eigenständigen Nutzerrollen innerhalb
der Anwendung.

## 3. Anforderungsquellen

| ID | Quelle | Beschreibung |
|---|---|---|
| QS-01 | Entwickler als potenzieller Endnutzer | Eigene Nutzungsbedürfnisse und bestätigte Produktentscheidungen |
| QS-02 | Projektaufgabe | Verbindliche akademische Anforderungen |
| QS-03 | Kursbuch | Methoden und Notationen des Software Engineerings |

## 4. Anforderungserhebung

Die bisherigen Anforderungen wurden aus der Analyse
der Projektaufgabe und der Festlegung eigener
Nutzungsbedürfnisse abgeleitet.

Die Produktentscheidungen betreffen insbesondere
den Funktionsumfang, die Nutzerrolle, die Währung,
die Budgetstruktur und die Datenspeicherung.

Externe Nutzerinterviews wurden bisher nicht durchgeführt.

## 5. Methodische Grundlage

Kursbuch: Software Engineering – An Introduction to
Key Activities, Processes, and Tools.

Kapitel 2.1: Defining some terms.
Kapitel 2.7.1: Elicitation.
