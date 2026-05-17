# RFTG.ApiService – TODOs

## Aufräumen
- [ ] WeatherForecast-Endpunkt und zugehöriges Record entfernen

## Spielzustand
- [ ] Datenmodell für Spieler und Spielerstand definieren (Record/Klasse)
- [ ] GET `/game` – aktuellen Spielzustand zurückgeben
- [ ] POST `/game/reset` – alle Spielerstände auf 0 zurücksetzen
- [ ] PATCH `/game/players/{id}` – einzelnen Spielerstand aktualisieren
- [ ] PUT `/game/players/{id}/color` – Spielerfarbe ändern
- [ ] PUT `/game/players/{id}/name` – Spielername ändern
- [ ] PUT `/game/playercount` – Spieleranzahl ändern (3–5)

## Spiellogik (serverseitig)
- [ ] Tile-Limit-Validierung (worldCount + devCount ≤ 15) im API erzwingen
- [ ] Minimalwert 0 für alle Zähler erzwingen
