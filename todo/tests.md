# RFTG.Tests – TODOs

## Aufräumen
- [x] WeatherForecast-Integrationstest entfernen

## Unit-Tests (GameStateService)
- [x] VP-Berechnung für alle Felder korrekt
- [x] Tile-Limit-Validierung: worldCount + devCount > 15 wird verhindert
- [x] Minimalwert-Validierung: Wert < 0 wird verhindert
- [x] Reset setzt alle Stände auf 0, Namen/Farben bleiben erhalten
- [x] Spieleranzahl erhöhen: neue Spieler mit Standardwerten
- [x] Spieleranzahl verringern: Daten der entfernten Spieler bleiben erhalten

## UI-Tests (Playwright)

> Tests authored; run with `npx playwright test` against a running Aspire AppHost (see tests/playwright/README.md). End-to-end runs are not automated in CI yet.

- [x] Playwright-Projekt einrichten
- [x] Spieler-VP ändert sich nach Counter-Klick
- [x] Führungs-Markierung wechselt zum führenden Spieler
- [x] Spielende-Hinweis erscheint bei 15 Tiles
- [x] Spielende-Hinweis erscheint bei leerem VP-Pool
- [x] Reset löscht alle Stände, Namen bleiben erhalten
- [x] Änderung auf einem Client ist auf zweitem Client sichtbar (Echtzeit-Sync)
