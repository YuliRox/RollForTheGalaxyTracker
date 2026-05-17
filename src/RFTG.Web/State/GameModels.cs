namespace RFTG.Web.State;

/// <summary>
/// The fixed palette of player accent colours available in the physical game.
/// All five entries match the default colours assigned to players 1–5.
/// </summary>
public static class PlayerPalette
{
    public static readonly IReadOnlyList<string> Colors =
        ["#22d3ee", "#f87171", "#4ade80", "#f59e0b", "#c084fc"];
}

/// <summary>
/// All mutable score fields for a single player.
/// </summary>
public sealed class PlayerScores
{
    public int WorldCount { get; set; }
    public int WorldVp { get; set; }
    public int WorldBonusVp { get; set; }
    public int DevCount { get; set; }
    public int DevVp { get; set; }
    public int DevBonusVp { get; set; }
    public int VpChips { get; set; }
    public int Goals { get; set; }
    public int Settler2Pt { get; set; }
    public int Settler4Pt { get; set; }

    /// <summary>
    /// Sum of all VP contributions for this player.
    /// Settler2Pt = 1 VP each; Settler4Pt = 2 VP each.
    /// </summary>
    public int TotalVp =>
        WorldVp + WorldBonusVp +
        DevVp + DevBonusVp +
        VpChips + Goals +
        (Settler2Pt * 1) +
        (Settler4Pt * 2);

    /// <summary>
    /// Combined tile count (worlds + developments). Reaching 15 triggers end-of-game
    /// but there is no hard cap — tiles can exceed 15.
    /// </summary>
    public int TileTotal => WorldCount + DevCount;

    public PlayerScores Clone() => (PlayerScores)MemberwiseClone();

    public void Reset()
    {
        WorldCount = 0; WorldVp = 0; WorldBonusVp = 0;
        DevCount = 0; DevVp = 0; DevBonusVp = 0;
        VpChips = 0; Goals = 0;
        Settler2Pt = 0; Settler4Pt = 0;
    }
}

/// <summary>
/// A single participant in the game. Up to 5 players are always kept in memory;
/// only <see cref="GameState.ActivePlayers"/> are visible.
/// </summary>
public sealed class Player
{
    public int Index { get; init; }
    public string Name { get; private set; }
    public string Color { get; private set; }
    public PlayerScores Scores { get; } = new();

    public Player(int index)
    {
        Index = index;
        Name = $"Spieler {index + 1}";
        Color = DefaultColors[index % DefaultColors.Count];
    }

    /// <summary>Default colour palette — mirrors <see cref="PlayerPalette.Colors"/>.</summary>
    public static readonly IReadOnlyList<string> DefaultColors = PlayerPalette.Colors;

    /// <summary>Internal mutator — only <see cref="InMemoryGameStateService"/> should call this.</summary>
    internal void SetName(string name) => Name = name;

    /// <summary>Internal mutator — only <see cref="InMemoryGameStateService"/> should call this.</summary>
    internal void SetColor(string color) => Color = color;
}

/// <summary>
/// Top-level game state. Holds all 5 player slots; only the first
/// <see cref="PlayerCount"/> are exposed as <see cref="ActivePlayers"/>.
/// </summary>
public sealed class GameState
{
    private readonly List<Player> _allPlayers;

    public GameState()
    {
        _allPlayers = [.. Enumerable.Range(0, 5).Select(i => new Player(i))];
        PlayerCount = 2;
    }

    public int PlayerCount { get; private set; }

    /// <summary>Internal mutator — only <see cref="InMemoryGameStateService"/> should call this.</summary>
    internal void SetPlayerCount(int count) => PlayerCount = count;

    /// <summary>
    /// The currently visible players (indices 0 .. PlayerCount-1).
    /// Hidden players retain their data.
    /// </summary>
    public IReadOnlyList<Player> ActivePlayers =>
        _allPlayers.Take(PlayerCount).ToList().AsReadOnly();

    /// <summary>Full backing list — exposed for service mutations only.</summary>
    internal IReadOnlyList<Player> AllPlayers => _allPlayers.AsReadOnly();

    // VP-Chip pool ----------------------------------------------------------------

    public int VpChipPoolTotal => PlayerCount * 15;
    public int VpChipPoolRemaining => VpChipPoolTotal - ActivePlayers.Sum(p => p.Scores.VpChips);

    // End-of-game triggers --------------------------------------------------------

    /// <summary>True when any active player has 15 tiles OR the VP pool is empty.</summary>
    public bool EndOfGameTriggered =>
        ActivePlayers.Any(p => p.Scores.TileTotal >= 15) ||
        VpChipPoolRemaining <= 0;

    public bool EndOfGameDismissed { get; set; }
}
