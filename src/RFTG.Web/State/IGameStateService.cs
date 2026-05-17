namespace RFTG.Web.State;

/// <summary>
/// Score fields that can be incremented or decremented via <see cref="IGameStateService.AdjustScore"/>.
/// </summary>
public enum ScoreField
{
    WorldCount,
    WorldVp,
    WorldBonusVp,
    DevCount,
    DevVp,
    DevBonusVp,
    VpChips,
    Goals,
    Settler2Pt,
    Settler4Pt,
}

/// <summary>
/// Service contract for reading and mutating the shared RFTG game state.
/// <para>
/// <see cref="Current"/> returns a direct reference to the live <see cref="GameState"/>
/// object (not a snapshot). Callers must not mutate it directly; use the provided
/// mutation methods instead.
/// </para>
/// </summary>
public interface IGameStateService
{
    /// <summary>Live reference to the current game state. Read-only by convention.</summary>
    GameState Current { get; }

    /// <summary>Fired (outside any lock) after every successful state mutation.</summary>
    event Action? OnStateChanged;

    /// <summary>Set the number of active players (clamped 2–5).</summary>
    void SetPlayerCount(int count);

    /// <summary>Update a player's display name.</summary>
    void SetPlayerName(int index, string name);

    /// <summary>Update a player's accent colour (hex string, e.g. "#22d3ee").</summary>
    void SetPlayerColor(int index, string color);

    /// <summary>
    /// Add <paramref name="delta"/> (typically +1 or −1) to the specified field
    /// for the given player. Enforces floor of 0 and tile cap of 15.
    /// </summary>
    void AdjustScore(int playerIndex, ScoreField field, int delta);

    /// <summary>Zero all scores; preserve names, colours, and player count.</summary>
    void Reset();

    /// <summary>Mark the end-of-game hint as dismissed by the user.</summary>
    void DismissEndOfGame();
}
