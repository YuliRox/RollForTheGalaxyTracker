# RFTG Rivalry Punkte-Tracker – Spezifikation

---

## Datenmodell

### Spielerstand

| Feld | Bedeutung |
|---|---|
| Siedlungen – Anzahl | Anzahl gelegter Siedlungs-Tiles |
| Siedlungen – VP | Summe aufgedruckter VP auf Siedlungen |
| Siedlungen – Bonus-VP | Bonus-VP aus Siedlungs-Effekten |
| Entwicklungen – Anzahl | Anzahl gelegter Entwicklungs-Tiles |
| Entwicklungen – VP | Summe aufgedruckter VP auf Entwicklungen |
| Entwicklungen – Bonus-VP | Bonus-VP aus Entwicklungs-Effekten |
| VP-Chips | Gesammelte Chips aus dem gemeinsamen Pool |
| Ziele | Punkte aus Ambition-Zielen |
| Kugelschiff 2-Punkt | Anzahl 2-VP-Flächen im Kugelschiff |
| Kugelschiff 4-Punkt | Anzahl 4-VP-Flächen im Kugelschiff |

### Spieler

- Name (frei editierbar, Standard: „Spieler N")
- Identifikationsfarbe (auswählbar aus den im Spiel verfügbaren Farben, Standard aus Reihenfolge der Palette — keine freie Farbwahl)
- Spielerstand (alle Felder starten bei 0)

---

## VP-Berechnung

```
Gesamt-VP = Siedlungen-VP + Siedlungen-Bonus
          + Entwicklungen-VP + Entwicklungen-Bonus
          + VP-Chips
          + Ziele
          + Kugelschiff-2-Punkt × 1
          + Kugelschiff-4-Punkt × 2
```

```
Tile-Gesamt = Siedlungen-Anzahl + Entwicklungen-Anzahl  (max. 15)
```

---

## Features

### F-01 Spieleranzahl

- Unterstützte Spieleranzahl: 2 bis 5.
- Beim Erhöhen werden neue Spieler mit Standardwerten hinzugefügt.
- Beim Verringern werden Spieler hinten abgeschnitten; ihre Daten bleiben erhalten und werden wiederhergestellt, wenn die Anzahl wieder erhöht wird.

### F-02 Spieler-Identifikation

- Jeder Spieler hat einen frei editierbaren Namen.
- Jeder Spieler hat eine frei wählbare Farbe, die ihn in der gesamten UI kennzeichnet.

### F-03 Gesamt-VP-Anzeige

- Der berechnete Gesamt-VP-Wert wird pro Spieler prominent angezeigt.
- Führender Spieler wird hervorgehoben (höchster VP-Wert, VP > 0). Bei Gleichstand werden alle Führenden markiert.

### F-04 Tile-Fortschritt

- Zeigt den kombinierten Tile-Fortschritt (Siedlungen + Entwicklungen) auf einer Skala von 0 bis 15.
- Siedlungs- und Entwicklungs-Tiles sind durch zwei feste Farben unterschieden — unabhängig von der Spielerfarbe.
- Tile-Gesamt kann 15 nicht überschreiten; Erhöhungen über das Limit werden verhindert.

### F-05 Siedlungen

Drei separate Zähler: **Anzahl**, **VP gesamt**, **Bonus-VP**.

### F-06 Entwicklungen

Drei separate Zähler: **Anzahl**, **VP gesamt**, **Bonus-VP**.

### F-07 VP-Chips & Ziele

- **VP-Chips**: Direkt aus dem gemeinsamen Pool entnommene Chips.
- **Ziele**: Punkte aus abgeschlossenen Ambition-Zielen.

### F-08 Kugelschiff

- **2-Punkt-Flächen**: Zähler, jede Fläche = 1 VP. Wenn > 0, wird der resultierende VP-Wert inline angezeigt.
- **4-Punkt-Flächen**: Zähler, jede Fläche = 2 VP. Wenn > 0, wird der resultierende VP-Wert inline angezeigt.

### F-09 Zähler-Verhalten

- Alle Felder haben Minus- und Plus-Steuerelemente.
- Minimalwert ist 0; kein Unterschreiten möglich.
- Tile-Anzahl-Felder sind zusätzlich durch das Tile-Limit (15 gesamt) nach oben begrenzt.
- Gesamt-VP und alle abhängigen Anzeigen aktualisieren sich sofort bei jeder Änderung.

### F-10 VP-Chip-Pool

- Gesamtpool = Spieleranzahl × 15.
- Zeigt verbleibende VP-Chips im Pool (Gesamtpool minus Summe aller gesammelten Chips).
- Visuelle Warnstufen:
  - **Normal**: > 40 % verbleibend
  - **Warnung**: ≤ 40 % verbleibend
  - **Kritisch**: ≤ 20 % verbleibend

### F-11 Tile-Leader

- Zeigt, welcher Spieler aktuell die meisten Tiles gelegt hat, mit dessen Tile-Anzahl.
- Visuelle Warnstufen auf dem Weg zu 15:
  - **Warnung**: ≥ 10 Tiles
  - **Kritisch**: ≥ 13 Tiles
- Bei Gleichstand werden alle führenden Spieler angezeigt.

### F-12 Spielende-Hinweis

Wird ausgelöst durch:
1. Ein Spieler erreicht 15 Tiles.
2. Der VP-Chip-Pool sinkt auf 0.

Der Hinweis informiert darüber, dass die aktuelle Runde zu Ende gespielt wird, bevor gewertet wird. Er kann manuell geschlossen werden; die Wertung läuft normal weiter.

### F-13 Spiel zurücksetzen

- Setzt alle Spielerstände auf 0 zurück.
- Namen, Farben und Spieleranzahl bleiben erhalten.
- Erfordert eine Bestätigung, um versehentliches Zurücksetzen zu verhindern.

### F-15 Übersichtsseite (Display-Modus)

Eigene Seite unter `/display`, optimiert für ein dediziertes Display (z.B. zweiter Bildschirm, Tablet in der Tischmitte).

- Zeigt pro Spieler: Name, Identifikationsfarbe, Gesamt-VP, Führungs-Markierung.
- Zeigt den VP-Chip-Pool-Stand mit Warnstufe.
- Zeigt den aktuellen Tile-Leader mit Warnstufe.
- Spieler werden nach Gesamt-VP absteigend sortiert dargestellt.
- Rein lesend — keine Eingabefelder, keine Counter, keine Bearbeitungsfunktionen.
- Aktualisiert sich live über denselben Spielzustand wie die Hauptansicht.

### F-14 Zustand

- Der Spielzustand wird serverseitig gehalten und ist sofort für alle verbundenen Clients sichtbar (kein Reload nötig).
- Ein Neustart des Servers setzt den Zustand zurück — das ist bewusst akzeptiert.
- Startzustand: 2 Spieler mit Standardnamen, Standardfarben und Ständen auf 0.
