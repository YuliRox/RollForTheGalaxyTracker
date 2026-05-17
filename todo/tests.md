# RFTG.Tests – TODOs

## Aufräumen
- [x] WeatherForecast-Integrationstest entfernen

## Testinfrastruktur
- [x] AwesomeAssertions NuGet-Paket hinzufügen
- [x] Alle bestehenden Tests auf AwesomeAssertions + AAA-Pattern umschreiben

## Unit-Tests (GameStateService)
- [x] VP-Berechnung für alle Felder korrekt
- [x] Tile-Cap-Test entfernen und durch Test ersetzen der bestätigt dass Tiles 15 überschreiten können
- [x] Minimalwert-Validierung: Wert < 0 wird verhindert
- [x] Reset setzt alle Stände auf 0, Namen/Farben bleiben erhalten
- [x] Spieleranzahl erhöhen: neue Spieler mit Standardwerten
- [x] Spieleranzahl verringern: Daten der entfernten Spieler bleiben erhalten
- [x] Führungsberechnung: Spieler mit höchstem VP erhält Führungs-Flag
- [x] Führungsberechnung: Gleichstand — alle Führenden erhalten Flag
- [x] Führungsberechnung: kein Führungs-Flag wenn VP = 0
- [x] VP-Pool: verbleibende Chips korrekt berechnet
- [x] VP-Pool: Warnstufe Normal/Warnung/Kritisch korrekt gesetzt
- [x] Tile-Leader: Spieler mit meisten Tiles wird korrekt ermittelt
- [x] Tile-Leader: Gleichstand — alle Führenden werden aufgelistet
- [x] Tile-Leader: Warnstufe Normal/Warnung/Kritisch korrekt gesetzt
- [x] Spielende-Trigger: 15 Tiles löst Spielende aus
- [x] Spielende-Trigger: leerer VP-Pool löst Spielende aus
- [x] Kugelschiff: 4-Punkt-Flächen werden mit Faktor 2 gewertet

## Stabilität

- [ ] `WebFrontendRootReturnsOk` schlägt zuverlässig fehl, weil der Integrationstest einen eigenen AppHost in-process startet und dieser an den fixen LAN-Ports (5080/5443) hängenbleibt. Lösung: LAN-Endpoints nur registrieren, wenn nicht im Test-Kontext (`builder.ExecutionContext.IsRunMode` o.ä.), oder per Config-Schalter abschaltbar machen.

## UI-Tests (Playwright)

> Tests authored; run with `npx playwright test` against a running Aspire AppHost (see tests/playwright/README.md). End-to-end runs are not automated in CI yet.

### Aspire-Integration
- [x] Playwright-Projekt per `AddNpmApp` + `WithExplicitStart()` im AppHost registrieren
- [x] `WithReference(webfrontend)` setzen damit Aspire die Frontend-URL als Umgebungsvariable injiziert
- [x] `playwright.config.ts` auf Aspire-URL-Variable (`services__webfrontend__http__0`) umstellen statt hardcodierter URL
> Note: `WithCommand` in Aspire 13.3 requires a full `ExecuteCommandCallback` and offers no built-in "restart self" shortcut. The Aspire dashboard already shows a **Restart** button for any resource with `WithExplicitStart()`, which covers the repeat-run use case without a custom command.
- [~] `WithPlaywrightRepeatCommand()` für wiederholbares Ausführen aus dem Dashboard

- [x] Playwright-Projekt einrichten
- [x] Spieler-VP ändert sich nach Counter-Klick
- [x] Führungs-Markierung wechselt zum führenden Spieler
- [x] Spielende-Hinweis erscheint bei 15 Tiles
- [x] Spielende-Hinweis erscheint bei leerem VP-Pool
- [x] Reset löscht alle Stände, Namen bleiben erhalten
- [x] Änderung auf einem Client ist auf zweitem Client sichtbar (Echtzeit-Sync)
- [x] Spieleranzahl wechseln: neuer Spieler erscheint mit Standardwerten
- [x] Spieleranzahl verringern: Spieler verschwindet, Daten bei Erhöhung wieder da
- [x] Spielername inline editieren
- [x] Farbauswahl: nur definierte Spielfarben auswählbar
- [x] VP-Pool-Warnstufe wechselt bei kritischem Stand
- [x] Tile-Leader wechselt wenn anderer Spieler mehr Tiles hat
- [x] /display zeigt Spieler nach VP absteigend sortiert
- [x] /display aktualisiert sich live wenn Hauptansicht geändert wird
- [x] /display zeigt VP-Pool und Tile-Leader oben
