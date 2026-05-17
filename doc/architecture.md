# Architektur-Entscheidungen

## State-Management

**Entscheidung:** Der Spielzustand wird als Singleton in `RFTG.Web` gehalten — kein API-Aufruf für den laufenden Spielbetrieb.

**Begründung:** Blazor Server kommuniziert mit allen verbundenen Browsern bereits über SignalR-Circuits. Ein gemeinsamer Singleton-Service reicht aus, um den State über alle Geräte synchron zu halten: bei jeder Änderung benachrichtigt der Service alle abonnierten Komponenten, die dann `StateHasChanged()` aufrufen.

**Persistenz:** Aktuell in-memory. Ein Serverneustart bedeutet ein neues Spiel — das ist bewusst akzeptiert.

---

## Erweiterbarkeit: spätere API-Persistenz

Der State-Zugriff wird hinter einem Interface abstrahiert:

```
IGameStateService
  └── InMemoryGameStateService   (RFTG.Web, aktuelle Implementierung)
  └── ApiGameStateService        (RFTG.Web, zukünftig — ruft RFTG.ApiService auf)
```

`RFTG.ApiService` bleibt im Solution erhalten, aber ohne Spiellogik. Wenn Persistenz gewünscht wird:
1. Endpunkte in `RFTG.ApiService` implementieren.
2. `ApiGameStateService` in `RFTG.Web` implementieren.
3. DI-Registrierung in `Program.cs` von `InMemoryGameStateService` auf `ApiGameStateService` umstellen.

Der Rest der App (`RFTG.Web`-Komponenten) bleibt unverändert.

---

## Echtzeit-Sync

Alle Clients teilen dieselbe `IGameStateService`-Instanz (Singleton). Das Service-Interface schreibt ein Event-Modell vor (`OnStateChanged`). Blazor-Komponenten abonnieren dieses Event und rufen `StateHasChanged()` auf, wenn es feuert.

Explizites SignalR oder Polling ist nicht nötig — Blazor Server erledigt das über seine bestehenden Circuits.
