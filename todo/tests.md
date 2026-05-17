# RFTG.Tests – TODOs

## Aufräumen
- [ ] WeatherForecast-Integrationstest entfernen

## API-Tests
- [ ] GET `/game` gibt initialen Spielzustand zurück
- [ ] PATCH `/game/players/{id}` aktualisiert Spielerstand korrekt
- [ ] Tile-Limit-Validierung: worldCount + devCount > 15 wird abgelehnt
- [ ] Minimalwert-Validierung: Wert < 0 wird abgelehnt
- [ ] POST `/game/reset` setzt alle Stände auf 0, Namen/Farben bleiben erhalten
- [ ] PUT `/game/playercount` mit gültigem Wert (3–5)
- [ ] PUT `/game/playercount` mit ungültigem Wert wird abgelehnt

## UI-Tests (Playwright)
- [ ] Playwright-Projekt einrichten
- [ ] Spieler-VP ändert sich nach Counter-Klick
- [ ] Führungs-Markierung wechselt zum führenden Spieler
- [ ] Spielende-Hinweis erscheint bei 15 Tiles
- [ ] Spielende-Hinweis erscheint bei leerem VP-Pool
- [ ] Reset löscht alle Stände, Namen bleiben erhalten
