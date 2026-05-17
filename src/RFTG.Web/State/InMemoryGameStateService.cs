using Microsoft.Extensions.Logging;

namespace RFTG.Web.State;

/// <summary>
/// Singleton, in-memory implementation of <see cref="IGameStateService"/>.
/// All mutations are protected by a lock; <see cref="OnStateChanged"/> is
/// fired outside the lock to avoid re-entrant deadlocks.
/// </summary>
public sealed partial class InMemoryGameStateService : IGameStateService
{
    private readonly Lock _lock = new();
    private readonly ILogger<InMemoryGameStateService> _logger;

    public InMemoryGameStateService(ILogger<InMemoryGameStateService> logger)
    {
        _logger = logger;
    }

    public GameState Current { get; } = new();

    public event Action? OnStateChanged;

    // ── LoggerMessage delegates (CA1848) ─────────────────────────────────────

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "SetPlayerCount: count {Count} is out of range (2–5); ignoring")]
    private partial void LogPlayerCountOutOfRange(int count);

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "SetPlayerName: name is null or empty for player {Index}; ignoring")]
    private partial void LogPlayerNameEmpty(int index);

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "SetPlayerColor: color '{Color}' is not part of the palette")]
    private partial void LogColorNotInPalette(string color);

    // ── Player count ─────────────────────────────────────────────────────────────

    public void SetPlayerCount(int count)
    {
        if (count < 2 || count > 5)
        {
            LogPlayerCountOutOfRange(count);
            return;
        }
        lock (_lock) { Current.SetPlayerCount(count); }
        NotifyChanged();
    }

    // ── Player identity ───────────────────────────────────────────────────────────

    public void SetPlayerName(int index, string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            LogPlayerNameEmpty(index);
            return;
        }
        lock (_lock) { PlayerAt(index).SetName(name); }
        NotifyChanged();
    }

    public void SetPlayerColor(int index, string color)
    {
        // Only accept colours from the fixed palette; log warning and ignore unknown values.
        if (!PlayerPalette.Colors.Contains(color))
        {
            LogColorNotInPalette(color);
            return;
        }

        bool changed;
        lock (_lock)
        {
            var target = PlayerAt(index);

            // No-op: already has requested colour.
            if (target.Color == color)
                return;

            // Swap: find any other slot that currently holds the requested colour.
            var otherHolder = Current.AllPlayers
                .FirstOrDefault(p => p.Index != index && p.Color == color);

            string previousColor = target.Color;
            target.SetColor(color);
            otherHolder?.SetColor(previousColor);

            changed = true;
        }

        if (changed) NotifyChanged();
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
            foreach (var player in Current.AllPlayers)
                player.Scores.Reset();
            Current.EndOfGameDismissed = false;
        }
        NotifyChanged();
    }

    // ── End-of-game ───────────────────────────────────────────────────────────────

    public void DismissEndOfGame()
    {
        lock (_lock) { Current.EndOfGameDismissed = true; }
        NotifyChanged();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────────

    private Player PlayerAt(int index)
    {
        // AllPlayers always has 5 entries.
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Current.AllPlayers.Count, nameof(index));
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 0, nameof(index));

        return Current.AllPlayers[index];
    }

    /// <summary>
    /// Apply <paramref name="delta"/> to <paramref name="field"/> on <paramref name="scores"/>.
    /// Returns false (no-op) when validation prevents the change.
    /// </summary>
    private static bool ApplyDelta(PlayerScores scores, ScoreField field, int delta)
    {
        // Compute candidate value
        int current = GetField(scores, field);
        int next = Math.Max(0, current + delta);  // floor 0

        if (next == current) return false;

        SetField(scores, field, next);
        return true;
    }

    private static int GetField(PlayerScores s, ScoreField f) => f switch
    {
        ScoreField.WorldCount => s.WorldCount,
        ScoreField.WorldVp => s.WorldVp,
        ScoreField.WorldBonusVp => s.WorldBonusVp,
        ScoreField.DevCount => s.DevCount,
        ScoreField.DevVp => s.DevVp,
        ScoreField.DevBonusVp => s.DevBonusVp,
        ScoreField.VpChips => s.VpChips,
        ScoreField.Goals => s.Goals,
        ScoreField.Settler2Pt => s.Settler2Pt,
        ScoreField.Settler4Pt => s.Settler4Pt,
        _ => throw new ArgumentOutOfRangeException(nameof(f))
    };

    private static void SetField(PlayerScores s, ScoreField f, int value)
    {
        switch (f)
        {
            case ScoreField.WorldCount: s.WorldCount = value; break;
            case ScoreField.WorldVp: s.WorldVp = value; break;
            case ScoreField.WorldBonusVp: s.WorldBonusVp = value; break;
            case ScoreField.DevCount: s.DevCount = value; break;
            case ScoreField.DevVp: s.DevVp = value; break;
            case ScoreField.DevBonusVp: s.DevBonusVp = value; break;
            case ScoreField.VpChips: s.VpChips = value; break;
            case ScoreField.Goals: s.Goals = value; break;
            case ScoreField.Settler2Pt: s.Settler2Pt = value; break;
            case ScoreField.Settler4Pt: s.Settler4Pt = value; break;
            default: throw new ArgumentOutOfRangeException(nameof(f));
        }
    }

    private void NotifyChanged() => OnStateChanged?.Invoke();
}
