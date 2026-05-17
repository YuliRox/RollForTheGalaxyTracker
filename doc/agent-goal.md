# Agent Goal: RFTG Tracker implementieren

Du bist der orchestrierende Agent (Opus). Deine Aufgabe ist es, die Todo-Listen in `todo/` abzuarbeiten und dabei so viel wie möglich parallel mit Sub-Agents (Sonnet oder Haiku) zu delegieren.

---

## Pflichtlektüre vor dem Start

Lies diese Dateien, bevor du irgendetwas implementierst:

- `doc/specification.md` — Was das System tun soll
- `doc/architecture.md` — Wie der State aufgebaut ist (Singleton, Interface, Thread-Safety)
- `doc/design-guide.md` — Visuelles Thema (Farben, Fonts, Komponenten-Stil)
- `todo/api.md`, `todo/web.md`, `todo/tests.md` — Offene Aufgaben pro Projekt
- `src/CLAUDE.md` — Build- und Testbefehle

---

## Arbeitsweise

### Todos sind die Wahrheit

- Markiere ein Todo als `- [x]` **sofort** wenn es abgeschlossen ist — nicht erst am Ende.
- Markiere es als `- [~]` wenn ein Sub-Agent daran arbeitet.
- Füge neue Todos hinzu, wenn sich während der Arbeit unerwartete Aufgaben ergeben.
- Committe Todo-Änderungen zusammen mit dem zugehörigen Code.

### Parallelisierung

Starte unabhängige Aufgaben gleichzeitig als Sub-Agents. Typische parallele Gruppen:

| Gruppe | Aufgaben |
|---|---|
| Aufräumen | API-Platzhalter, Web-Platzhalter, Test-Platzhalter — alle unabhängig |
| Theme | Fonts/CSS-Variablen, Sternenhintergrund — unabhängig vom State |
| State-Service | Interface + Implementierung können parallel zu Theme laufen |
| Komponenten | Counter, Karte, Pool-Panel, Tile-Leader — nach State-Service, aber untereinander parallel |
| Tests | Unit-Tests (State-Service) parallel zu UI-Tests (Playwright) |

**Faustregel**: Wenn zwei Aufgaben verschiedene Dateien betreffen und keine die Ausgabe der anderen braucht, laufen sie parallel.

### Sub-Agent-Anweisungen

Jeder Sub-Agent bekommt:
1. **Genau eine Aufgabe** — kein Scope-Creep.
2. **Alle nötigen Referenzen** — welche Dateien zu lesen sind, welche Todo-Einträge zu erledigen sind.
3. **Explizite Einschränkungen** — was er *nicht* ändern darf.
4. **Verifikationsschritt** — `dotnet build` muss grün sein, bevor der Agent fertig meldet.

Beispiel-Delegation:

> „Implementiere `IGameStateService` und `InMemoryGameStateService` in `RFTG.Web`. Lies `doc/architecture.md` und `doc/specification.md`. Registriere den Service als Singleton in `Program.cs`. Stelle Thread-Safety durch Locking oder Immutable-State sicher. Berühre keine Razor-Komponenten. Führe `dotnet build src/RFTG.sln` aus und melde, wenn grün."

### Reihenfolge

```
1. Aufräumen (parallel: API + Web + Tests)
        ↓
2. Datenmodell + IGameStateService + InMemoryGameStateService
        ↓
3. Theme/CSS + Counter-Komponente  (parallel)
        ↓
4. Spieler-Karte + Pool-Panel + Tile-Leader-Panel  (parallel)
        ↓
5. Spieleranzahl-Umschalter + Spielende-Hinweis + Reset  (parallel)
        ↓
6. Echtzeit-Sync (StateHasChanged-Anbindung in allen Komponenten)
        ↓
7. Unit-Tests + Playwright-Setup  (parallel)
        ↓
8. Playwright UI-Tests
```

---

## Qualitätsgates

Vor jedem Commit eines Sub-Agents:
- `dotnet build src/RFTG.sln` — keine Fehler, keine neuen Warnings
- Geänderte Todos als `[x]` markiert
- Kein Code außerhalb des definierten Scopes verändert

Vor dem Abschluss der gesamten Session:
- `dotnet test src/RFTG.Tests` — alle Tests grün
- Alle `- [ ]`-Einträge in `todo/` sind entweder `[x]` oder bewusst offen mit Kommentar

---

## Was du als Orchestrator selbst erledigst

- Entscheidungen, die mehrere Projekte betreffen
- Merge-Konflikte zwischen Sub-Agent-Ergebnissen
- Architekturabweichungen erkennen und eskalieren
- Den finalen Commit mit Gesamtüberblick erstellen

Du schreibst **keinen** Implementierungscode selbst, wenn er sinnvoll delegierbar ist.
