# RFTG Rivalry Tracker – Design Guide

Visuelles Thema: dunkles Sci-Fi / Weltraum. Tiefes Dunkelblau als Hintergrund, cyan-blaue Leuchtakzente, monospaced Futurismus-Schriften.

> CSS-Selektoren, Klassen- und Komponentennamen in diesem Dokument stammen aus der HTML-Referenzimplementierung und sind **Orientierung, keine Vorschrift**. Die Blazor-Implementierung kann abweichende Komponentennamen und Strukturen verwenden.

---

## Farben

### CSS Custom Properties

```css
:root {
  --bg:     #06080f;  /* Seitenhintergrund */
  --panel:  #0c1120;  /* Karten- und Panel-Hintergrund */
  --border: #1a2540;  /* Rahmenfarbe */
  --glow:   #4fa3ff;  /* Haupt-Leuchtakzent (blau) */
  --star:   #ffe87c;  /* Gold (Führungs-Badge, Spielende) */
}
```

### Textfarben

| Verwendung | Wert |
|---|---|
| Primärer Text | `#c8d8f0` |
| Sekundärer Text (Bezeichner) | `#7090b0` |
| Gedimmter Text (Labels) | `#4a6080` |
| Sehr gedimmter Text (Sektions-Heads) | `#3a5878` |
| Weiß (Überschriften, Namen) | `#ffffff` |

### Statusfarben

| Zustand | Farbe | Verwendung |
|---|---|---|
| Normal | `--glow` `#4fa3ff` | VP-Pool-Balken, Glow-Effekte |
| Warnung | `#f59e0b` | VP-Pool ≤ 40 %, Tiles ≥ 10 |
| Kritisch | `#e74c3c` | VP-Pool ≤ 20 %, Tiles ≥ 13 |
| Tile-Siedlung | `#38bdf8` | Blaue Balken-Segmente (Worlds) |
| Tile-Leader-Normal | `#4ade80` | Grüner Tile-Leader-Balken |
| Tile-Max (15. Segment) | `#c0392b` | Letztes Segment bei vollem Ausbau |
| Fehler/Abbrechen-Hover | `#e74c3c` | Modal-Cancel-Button |

### Spieler-Akzentfarben (Standard-Palette)

```
Spieler 1: #22d3ee  (Cyan)
Spieler 2: #f87171  (Rot)
Spieler 3: #4ade80  (Grün)
Spieler 4: #f59e0b  (Amber)
Spieler 5: #c084fc  (Lila)
```

Jede Spieler-Karte verwendet ihre Akzentfarbe als CSS Custom Property `--accent`, die alle farbigen Elemente der Karte steuert: Top-Border, Glow-Effekte, VP-Zahl, Tile-Balken-Segmente (Devs), Counter-Button-Hover.

---

## Typografie

Beide Schriften via Google Fonts eingebunden:

```html
<link href="https://fonts.googleapis.com/css2?family=Orbitron:wght@400;700;900&family=Exo+2:wght@300;400;600&display=swap" rel="stylesheet">
```

| Schrift | Gewichte | Verwendung |
|---|---|---|
| **Orbitron** | 400, 700, 900 | Überschriften, Spielernamen, alle Zahlen, Buttons, Badges |
| **Exo 2** | 300, 400, 600 | Fließtext, Labels, Modal-Textarea |

### Schriftgrößen (typische Werte)

| Element | Größe |
|---|---|
| Seiten-Titel | `clamp(1rem, 4vw, 1.8rem)` |
| Gesamt-VP-Zahl (groß) | `2.8rem` |
| VP-Pool-Zahl | `1.8rem` |
| Spieler-Name (Input) | `0.78rem` |
| Counter-Wert | `0.8rem` |
| Sektion-Überschrift | `0.6rem` |
| Zeilenlabels | `0.67–0.68rem` |
| Sehr kleine Labels | `0.58–0.62rem` |

Generell: alle Überschriften, Badges und Button-Texte werden `text-transform: uppercase` und `letter-spacing` (0.1–0.22em) gesetzt.

---

## Layout

### Seitenstruktur

```
body
└── #stars           (fixed, z-index 0, dekorativ)
└── #wb              (fixed, z-index 100, Spielende-Overlay)
└── .modal-bg        (fixed, z-index 200, Import-Modal)
└── .wrapper         (max-width 1100px, auto-zentriert, z-index 1)
    ├── header
    │   ├── .header-center   (Titel + Untertitel)
    │   └── .player-switcher (absolut, rechts oben)
    ├── #vp-pool-panel
    ├── .players      (CSS Grid, dynamische Spalten)
    └── .reset-row
```

### Responsive Grid

```css
/* Desktop */
3 Spieler → grid-template-columns: repeat(3, 1fr)
4 Spieler → grid-template-columns: repeat(4, 1fr)
5 Spieler → grid-template-columns: repeat(5, 1fr)

/* Mobil (≤ 640px) */
.players { grid-template-columns: 1fr !important; }
```

---

## Komponenten

### Spieler-Karte (`.card`)

```css
background: var(--panel);           /* #0c1120 */
border: 1px solid var(--border);    /* #1a2540 */
border-radius: 14px;
padding: 14px 12px 16px;
```

**Top-Akzentlinie** (Pseudo-Element `::before`):

```css
height: 3px;
background: var(--accent);
box-shadow: 0 0 12px var(--accent);
```

**Führungs-Badge** (`.lead-badge`):
- Positioniert `top: 9px; right: 9px`
- Hintergrund `--star` (`#ffe87c`), Textfarbe `#000`
- `opacity: 0` standard, `opacity: 1` wenn `.card.leading`
- Transition `opacity 0.3s`

### Tile-Balken (`.bar-track`)

15 gleichbreite Segmente (`flex: 1`), Höhe 6 px, `border-radius: 3px`, Lücke 2 px.

```css
.bar-seg         { background: #0f1a2e; }          /* leer */
.bar-seg.w       { background: #38bdf8; box-shadow: 0 0 3px #38bdf8; }   /* Siedlung */
.bar-seg.d       { background: var(--accent); ... } /* Entwicklung */
.bar-seg.max     { background: #c0392b; box-shadow: 0 0 5px #c0392b; }   /* voll */
```

### Counter (`.ctr`)

```
[−]  [Wert]  [+]
```

- Buttons: 24×24 px, `border-radius: 5px`, Hintergrund `#0d1626`
- Hover-Zustand: `background: var(--accent); color: #000; box-shadow: 0 0 7px var(--accent)`
- Wert: Orbitron, 0.8 rem, Breite 26 px, zentriert

### VP-Pool-Panel (`#vp-pool-panel`)

Gleiche Karten-Gestaltung wie `.card`. Zwei horizontale Zeilen (VP-Chips und Tiles), getrennt durch `.vpp-divider`.

Fortschrittsbalken: `height: 10px; border-radius: 5px; overflow: hidden`. Der farbige Innen-Balken hat `transition: width 0.4s ease, background 0.4s`.

### Spielende-Overlay (`#wb`)

```css
position: fixed; inset: 0;
background: rgba(6, 8, 15, 0.93);
z-index: 100;
display: flex; flex-direction: column; align-items: center; justify-content: center;
```

Titel-Text: Orbitron 900, `clamp(1.3rem, 6vw, 2.6rem)`, Farbe `--star`, `text-shadow: 0 0 30px var(--star)`.

### Import-Modal (`.modal`)

```css
background: #0d1728;
border: 1px solid #1a2f50;
border-radius: 14px;
max-width: 460px;
```

Hintergrund `.modal-bg`: `rgba(6, 8, 15, 0.88)`. Klick auf Hintergrund schließt das Modal.

---

## Interaktions-Muster

### Glow-Hover

Fast alle interaktiven Elemente reagieren auf `:hover` mit der Spieler-Akzentfarbe oder `--glow`:

```css
button:hover {
  background: var(--accent);   /* oder --glow */
  color: #000;
  box-shadow: 0 0 7px var(--accent);
}
```

### Spieler-Name (Inline-Edit)

```css
border: none;
border-bottom: 1px solid var(--border);
background: transparent;
/* focus: */
border-bottom-color: var(--accent);
```

### Reset-Button (destruktiv)

Hover färbt den Rahmen und Text in Rot (`#e74c3c`) mit schwachem rotem Glow — visuell als gefährliche Aktion markiert.

---

## Animationen

| Element | Animation |
|---|---|
| Sterne | `twinkle`: Opacity wechselt zwischen `--o` und `--o × 0.15`, Dauer 2–6 s, `alternate` |
| Fortschrittsbalken | CSS `transition: width 0.4s ease` |
| Führungs-Badge | CSS `transition: opacity 0.3s` |
| VP-Farb-Übergänge | CSS `transition: color 0.3s` |
| Counter-Hover | CSS `transition: background 0.1s, color 0.1s, box-shadow 0.1s` |
