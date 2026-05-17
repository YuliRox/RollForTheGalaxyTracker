# RFTG.Web – TODOs

## Aufräumen
- [ ] Placeholder-Seiten entfernen (Counter, Weather, Home-Platzhalter)
- [ ] WeatherApiClient entfernen
- [ ] Standard-Bootstrap-CSS durch projektspezifisches Theme ersetzen

## Theme & Design
- [ ] Orbitron + Exo 2 (Google Fonts) einbinden
- [ ] CSS Custom Properties für Farbpalette anlegen (siehe `doc/design-guide.md`)
- [ ] Animierten Sternenhintergrund implementieren (F-15)

## State-Service
- [ ] `IGameStateService` mit `OnStateChanged`-Event definieren
- [ ] `InMemoryGameStateService` als Singleton-Implementierung anlegen
- [ ] Thread-Safety für Mutationen sicherstellen (Lock oder Immutable-State-Pattern)
- [ ] In `Program.cs` registrieren
- [ ] Basis-Datenmodell: `GameState`, `Player`, `PlayerScores` (in `RFTG.Web`; bei späterer API-Anbindung in eigenes Shared-Projekt extrahieren)

## Komponenten

### Spieler-Karte (F-02 – F-09)
- [ ] Spieler-Karte Grundstruktur mit Akzentfarbe
- [ ] Farb-Picker (F-02)
- [ ] Editierbarer Spielername (F-02)
- [ ] Gesamt-VP-Anzeige mit Führungs-Markierung (F-03)
- [ ] Tile-Fortschrittsbalken 0–15, Siedlungen/Entwicklungen visuell unterschieden (F-04)
- [ ] Siedlungen-Sektion: Anzahl, VP, Bonus-VP (F-05)
- [ ] Entwicklungen-Sektion: Anzahl, VP, Bonus-VP (F-06)
- [ ] VP-Chips & Ziele-Sektion (F-07)
- [ ] Kugelschiff-Sektion mit Live-VP-Hinweis (F-08)
- [ ] Counter-Komponente (−/Wert/+, Min 0, Tile-Cap) (F-09)

### Übersichts-Panel (F-10, F-11)
- [ ] VP-Chip-Pool-Anzeige mit Warnstufen (F-10)
- [ ] Tile-Leader-Anzeige mit Warnstufen (F-11)

### Spieleranzahl (F-01)
- [ ] Spieleranzahl-Umschalter (2/3/4/5) im Header
- [ ] Spieler werden beim Verringern nur ausgeblendet, Daten bleiben erhalten

### Spielende (F-12)
- [ ] Spielende-Hinweis bei 15 Tiles (F-12)
- [ ] Spielende-Hinweis bei leerem VP-Pool (F-12)

### Globale Aktionen (F-13)
- [ ] Reset-Button mit Bestätigung (F-13)

## Echtzeit-Sync
- [ ] Blazor-Komponenten abonnieren `OnStateChanged` und rufen `StateHasChanged()` auf
- [ ] Sicherstellen, dass `InvokeAsync(StateHasChanged)` thread-safe aufgerufen wird
