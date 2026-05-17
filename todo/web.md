# RFTG.Web – TODOs

## Aufräumen
- [x] Placeholder-Seiten entfernen (Counter, Weather, Home-Platzhalter)
- [x] WeatherApiClient entfernen
- [x] Standard-Bootstrap-CSS durch projektspezifisches Theme ersetzen

## Theme & Design
- [x] Orbitron + Exo 2 (Google Fonts) einbinden
- [x] Schriftarten lokal einbetten: woff2-Dateien nach `wwwroot/fonts/` herunterladen, Google-Fonts-CDN-Link durch lokale `@font-face`-Regeln ersetzen
- [x] CSS Custom Properties für Farbpalette anlegen (siehe `doc/design-guide.md`)
- [x] Animierten Sternenhintergrund implementieren (F-15)

## State-Service
- [x] `IGameStateService` mit `OnStateChanged`-Event definieren
- [x] `InMemoryGameStateService` als Singleton-Implementierung anlegen
- [x] Thread-Safety für Mutationen sicherstellen (Lock oder Immutable-State-Pattern)
- [x] In `Program.cs` registrieren
- [x] Basis-Datenmodell: `GameState`, `Player`, `PlayerScores` (in `RFTG.Web`; bei späterer API-Anbindung in eigenes Shared-Projekt extrahieren)

## Komponenten

### Spieler-Karte (F-02 – F-09)
- [x] Spieler-Karte Grundstruktur mit Akzentfarbe
- [x] Farb-Picker (F-02)
- [x] Editierbarer Spielername (F-02)
- [x] Gesamt-VP-Anzeige mit Führungs-Markierung (F-03)
- [x] Tile-Fortschrittsbalken 0–15, Siedlungen/Entwicklungen visuell unterschieden (F-04)
- [x] Siedlungen-Sektion: Anzahl, VP, Bonus-VP (F-05)
- [x] Entwicklungen-Sektion: Anzahl, VP, Bonus-VP (F-06)
- [x] VP-Chips & Ziele-Sektion (F-07)
- [x] Kugelschiff-Sektion mit Live-VP-Hinweis (F-08)
- [x] Counter-Komponente (−/Wert/+, Min 0) (F-09)
- [x] Tile-Cap von 15 aus Counter entfernen — kein hartes Limit, Tiles können 15 überschreiten

### Übersichts-Panel (F-10, F-11)
- [x] VP-Chip-Pool-Anzeige mit Warnstufen (F-10)
- [x] Tile-Leader-Anzeige mit Warnstufen (F-11)

### Spieleranzahl (F-01)
- [x] Spieleranzahl-Umschalter (2/3/4/5) im Header
- [x] Spieler werden beim Verringern nur ausgeblendet, Daten bleiben erhalten

### Spielende (F-12)
- [x] Spielende-Hinweis bei 15 Tiles (F-12)
- [x] Spielende-Hinweis bei leerem VP-Pool (F-12)

### Globale Aktionen (F-13)
- [x] Reset-Button mit Bestätigung (F-13)

## Echtzeit-Sync
- [x] Blazor-Komponenten abonnieren `OnStateChanged` und rufen `StateHasChanged()` auf
- [x] Sicherstellen, dass `InvokeAsync(StateHasChanged)` thread-safe aufgerufen wird

## Bugfixes

### Progressbars
<!-- Fix: each panel caches a value-snapshot in HandleStateChanged and skips InvokeAsync(StateHasChanged) when nothing visible changed, preventing mid-transition DOM mutations. -->
- [x] Ursache der sprunghaften Progressbar-Animationen analysieren (vermutlich State-Updates triggern Re-Render bevor Transition abgeschlossen)
- [x] Progressbars stabilisieren — Wert darf sich nur ändern wenn tatsächlich eine Nutzerinteraktion stattgefunden hat, nicht bei jedem StateHasChanged

## Neue Features

### Übersichtsseite (Display-Modus)
- [x] Eigene Route `/display` anlegen
- [x] Kompakte Ansicht: nur die wichtigsten Spielinformationen (Spieler-VP, Führung, VP-Pool-Stand, Tile-Leader)
- [x] Kein Bearbeitungsmodus — rein lesend, keine Counter oder Eingabefelder
- [x] Optimiert für ein dediziertes Display (z.B. zweiter Bildschirm, Tablet in Tischmitte)
- [x] Aktualisiert sich live über denselben `IGameStateService` wie die Hauptansicht
- [x] Layout für vertikalen Screen optimieren (Portrait-Orientierung, einspaltig, große Schrift)
- [x] Link zur `/display`-Seite in der Hauptnavigation ergänzen
- [x] VP-Pool und Tile-Leader oben nebeneinander, Spielerliste sortiert darunter

## Bugfixes

### Kontrast
- [x] Überschriften-Kontrast erhöhen — auf dunklem Hintergrund zu wenig lesbar (hellere Farbe oder stärkere Gewichtung)

### Tile-Progressbar
- [x] Zweifarbige Darstellung: Siedlungs-Segmente in einer festen Farbe, Entwicklungs-Segmente in einer anderen festen Farbe — unabhängig von der Spielerfarbe (analog Design Guide: Siedlungen `#38bdf8`, Entwicklungen Akzent-unabhängig)

### Farbauswahl
- [x] Farbpicker auf definierte Liste der im Spiel verfügbaren Spielerfarben beschränken (keine freie Farbwahl mehr)
- [x] Jede Spielerfarbe darf nur einmal vergeben sein — bereits belegte Farben in der Auswahl deaktivieren bzw. ausblenden
- [x] Statt der dauerhaft sichtbaren Swatch-Leiste einen kleinen Button neben dem Spielernamen, der ein Popover/Dropdown mit den verfügbaren (noch unbenutzten) Farben öffnet

## State-Service Härtung

- [ ] `GameState.PlayerCount` Setter auf `private set` (oder Init-only) ändern — Mutation soll ausschließlich über `IGameStateService.SetPlayerCount` laufen. Analog prüfen: `Player.Name`, `Player.Color`, ggf. weitere öffentlich beschreibbare Properties.
- [ ] `InMemoryGameStateService.SetPlayerColor` schluckt ungültige Farben aktuell stumm (kein Event, kein Log). Stattdessen: entweder `ArgumentException` werfen oder einen `ILogger`-Warn-Eintrag schreiben, damit Aufrufer einen falschen Wert mitbekommen. Gleiches Pattern für andere stumme Reject-Pfade prüfen.

## AppHost

- [ ] `apiservice` läuft im AppHost mit, hat aber außer `/` und `/health` keinen Inhalt. Bis API-Persistenz tatsächlich gebraucht wird, mit `.WithExplicitStart()` markieren oder kurz auskommentieren — spart Startzeit und einen dauerhaft gelben Resource-Status.
