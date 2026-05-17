# RFTG Tracker – Gesamtfortschritt

Details pro Projekt in `todo/`.

---

## RFTG.ApiService → [todo/api.md](todo/api.md)

### Aufräumen
- [ ] Platzhalter entfernen

### Spielzustand-API
- [ ] Datenmodell definieren
- [ ] Endpunkte: GET, PATCH, PUT, POST/reset
- [ ] Spiellogik-Validierung (Tile-Cap, Minimalwert)

---

## RFTG.Web → [todo/web.md](todo/web.md)

### Aufräumen & Theme
- [ ] Platzhalter entfernen
- [ ] Design-Theme implementieren (Fonts, Farben, Sternenhintergrund)

### Komponenten
- [ ] Counter-Komponente
- [ ] Spieler-Karte (Farbe, Name, VP, Tiles, alle Sektionen)
- [ ] VP-Chip-Pool-Panel
- [ ] Tile-Leader-Panel
- [ ] Spieleranzahl-Umschalter

### Spielfluss
- [ ] Spielende-Hinweise (Tiles, VP-Pool)
- [ ] Reset mit Bestätigung

### State
- [ ] GameApiClient
- [ ] API-Anbindung + Persistenz

---

## RFTG.Tests → [todo/tests.md](todo/tests.md)

### API-Tests
- [ ] Platzhalter entfernen
- [ ] Endpunkt-Tests
- [ ] Validierungs-Tests

### UI-Tests
- [ ] Playwright einrichten
- [ ] Kern-Interaktionen testen
