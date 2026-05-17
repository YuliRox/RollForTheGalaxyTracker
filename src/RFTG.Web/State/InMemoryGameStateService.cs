namespace RFTG.Web.State;

/// <summary>
/// Singleton, in-memory implementation of <see cref="IGameStateService"/>.
/// All mutations are protected by a lock; <see cref="OnStateChanged"/> is
/// fired outside the lock to avoid re-entrant deadlocks.
/// </summary>
public sealed class InMemoryGameStateService : IGameStateService
{
    private readonly object _lock = new();
    private readonly GameState _state = new();

    public GameState Current => _state;

    public event Action? OnStateChanged;

    // ── Player count ─────────────────────────────────────────────────────────────

    public void SetPlayerCount(int count)
    {
        count = Math.Clamp(count, 2, 5);
        lock (_lock) { _state.PlayerCount = count; }
        NotifyChanged();
    }

    // ── Player identity ───────────────────────────────────────────────────────────

    public void SetPlayerName(int index, string name)
    {
        lock (_lock) { PlayerAt(index).Name = name; }
        NotifyChanged();
    }

    public void SetPlayerColor(int index, string color)
    {
        lock (_lock) { PlayerAt(index).Color = color; }
        NotifyChanged();
    }

    // ── Score adjustments ─────────────────────────────────────────────────────────

    public void AdjustScore(int playerIndex, ScoreField field, int delta)
    {
        bool changed;
        lock (_lock)
        {
            var scores = PlayerAt(playerIndex).Scores;
            changed = ApplyDelta(scores, field, delta);
        }
        if (changed) NotifyChanged();
    }

    // ── Reset ─────────────────────────────────────────────────────────────────────

    public void Reset()
    {
        lock (_lock)
        {
            foreach (var player in _state.AllPlayers)
                player.Scores.Reset();
            _state.EndOfGameDismissed = false;
        }
        NotifyChanged();
    }

    // ── End-of-game ───────────────────────────────────────────────────────────────

    public void DismissEndOfGame()
    {
        lock (_lock) { _state.EndOfGameDismissed = true; }
        NotifyChanged();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────────

    private Player PlayerAt(int index)
    {
        // AllPlayers always has 5 entries.
        if (index < 0 || index >= _state.AllPlayers.Count)
            throw new ArgumentOutOfRangeException(nameof(index));
        return _state.AllPlayers[index];
    }

    /// <summary>
    /// Apply <paramref name="delta"/> to <paramref name="field"/> on <paramref name="scores"/>.
    /// Returns false (no-op) when validation prevents the change.
    /// </summary>
    private static bool ApplyDelta(PlayerScores scores, ScoreField field, int delta)
    {
        // Compute candidate value
        int current = GetField(scores, field);
        int next    = Math.Max(0, current + delta);  // floor 0

        // Tile-count fields: combined tile total must not exceed 15
        if (field is ScoreField.WorldCount or ScoreField.DevCount)
        {
            int otherTiles = field == ScoreField.WorldCount ? scores.DevCount : scores.WorldCount;
            if (next + otherTiles > 15)
                next = 15 - otherTiles;   // clamp, don't refuse outright
        }

        if (next == current) return false;

        SetField(scores, field, next);
        return true;
    }

    private static int GetField(PlayerScores s, ScoreField f) => f switch
    {
        ScoreField.WorldCount   => s.WorldCount,
        ScoreField.WorldVp      => s.WorldVp,
        ScoreField.WorldBonusVp => s.WorldBonusVp,
        ScoreField.DevCount     => s.DevCount,
        ScoreField.DevVp        => s.DevVp,
        ScoreField.DevBonusVp   => s.DevBonusVp,
        ScoreField.VpChips      => s.VpChips,
        ScoreField.Goals        => s.Goals,
        ScoreField.Settler2Pt   => s.Settler2Pt,
        ScoreField.Settler4Pt   => s.Settler4Pt,
        _                       => throw new ArgumentOutOfRangeException(nameof(f))
    };

    private static void SetField(PlayerScores s, ScoreField f, int value)
    {
        switch (f)
        {
            case ScoreField.WorldCount:   s.WorldCount   = value; break;
            case ScoreField.WorldVp:      s.WorldVp      = value; break;
            case ScoreField.WorldBonusVp: s.WorldBonusVp = value; break;
            case ScoreField.DevCount:     s.DevCount     = value; break;
            case ScoreField.DevVp:        s.DevVp        = value; break;
            case ScoreField.DevBonusVp:   s.DevBonusVp   = value; break;
            case ScoreField.VpChips:      s.VpChips      = value; break;
            case ScoreField.Goals:        s.Goals        = value; break;
            case ScoreField.Settler2Pt:   s.Settler2Pt   = value; break;
            case ScoreField.Settler4Pt:   s.Settler4Pt   = value; break;
            default: throw new ArgumentOutOfRangeException(nameof(f));
        }
    }

    private void NotifyChanged() => OnStateChanged?.Invoke();
}
