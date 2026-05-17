# RFTG.Tests – TODOs

## Aufräumen
- [ ] WeatherForecast-Integrationstest entfernen

## Unit-Tests (GameStateService)
- [ ] VP-Berechnung für alle Felder korrekt
- [ ] Tile-Limit-Validierung: worldCount + devCount > 15 wird verhindert
- [ ] Minimalwert-Validierung: Wert < 0 wird verhindert
- [ ] Reset setzt alle Stände auf 0, Namen/Farben bleiben erhalten
- [ ] Spieleranzahl erhöhen: neue Spieler mit Standardwerten
- [ ] Spieleranzahl verringern: Daten der entfernten Spieler bleiben erhalten

## UI-Tests (Playwright)
- [ ] Playwright-Projekt einrichten
- [ ] Spieler-VP ändert sich nach Counter-Klick
- [ ] Führungs-Markierung wechselt zum führenden Spieler
- [ ] Spielende-Hinweis erscheint bei 15 Tiles
- [ ] Spielende-Hinweis erscheint bei leerem VP-Pool
- [ ] Reset löscht alle Stände, Namen bleiben erhalten
- [ ] Änderung auf einem Client ist auf zweitem Client sichtbar (Echtzeit-Sync)
