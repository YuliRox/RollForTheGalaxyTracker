using AwesomeAssertions;
using Microsoft.Extensions.Logging;
using RFTG.Web.State;

namespace RFTG.Tests;

// ---------------------------------------------------------------------------
// Minimal test logger that captures log entries for assertions.
// ---------------------------------------------------------------------------
file sealed class CapturingLogger<T> : ILogger<T>
{
    public List<(LogLevel Level, string Message)> Entries { get; } = [];

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state,
        Exception? exception, Func<TState, Exception?, string> formatter)
        => Entries.Add((logLevel, formatter(state, exception)));
}

public class GameStateServiceTests
{
    private static InMemoryGameStateService CreateService(
        ILogger<InMemoryGameStateService>? logger = null)
        => new(logger ?? new CapturingLogger<InMemoryGameStateService>());

    // ── 1. TotalVp calculation ────────────────────────────────────────────────

    [Fact]
    public void TotalVp_Calculation_SumsAllFieldsCorrectly()
    {
        // Arrange
        var svc = CreateService();
        svc.SetPlayerCount(2);

        svc.AdjustScore(0, ScoreField.WorldVp,      5);
        svc.AdjustScore(0, ScoreField.WorldBonusVp, 2);
        svc.AdjustScore(0, ScoreField.DevVp,        4);
        svc.AdjustScore(0, ScoreField.DevBonusVp,   1);
        svc.AdjustScore(0, ScoreField.VpChips,      3);
        svc.AdjustScore(0, ScoreField.Goals,        2);
        svc.AdjustScore(0, ScoreField.Settler2Pt,   2); // 2 × 1 VP = 2
        svc.AdjustScore(0, ScoreField.Settler4Pt,   1); // 1 × 2 VP = 2

        // Act
        var totalVp = svc.Current.ActivePlayers[0].Scores.TotalVp;

        // Assert — 5+2+4+1+3+2+2+2 = 21
        totalVp.Should().Be(21);
    }

    // ── 2. Tile limit ─────────────────────────────────────────────────────────

    [Fact]
    public void Tiles_CanExceed15_NoHardCap()
    {
        // Arrange
        var svc = CreateService();
        svc.SetPlayerCount(2);

        // Act — reach exactly 15
        for (int i = 0; i < 10; i++) svc.AdjustScore(0, ScoreField.WorldCount, 1);
        for (int i = 0; i < 5;  i++) svc.AdjustScore(0, ScoreField.DevCount,   1);

        // Assert — end-of-game triggered at 15
        var scores = svc.Current.ActivePlayers[0].Scores;
        scores.TileTotal.Should().Be(15);
        svc.Current.EndOfGameTriggered.Should().BeTrue();

        // Act — continue adding tiles past 15
        svc.AdjustScore(0, ScoreField.WorldCount, 1);
        svc.AdjustScore(0, ScoreField.DevCount, 1);

        // Assert — no cap applied, state accepts values beyond 15
        scores.WorldCount.Should().Be(11);
        scores.TileTotal.Should().Be(17);
        scores.DevCount.Should().Be(6);
        svc.Current.EndOfGameTriggered.Should().BeTrue();
    }

    // ── 3. Minimum clamp ─────────────────────────────────────────────────────

    [Fact]
    public void Minimum_Clamps_BelowZero_ToZero()
    {
        // Arrange
        var svc = CreateService();
        svc.SetPlayerCount(2);

        // Act
        foreach (ScoreField field in Enum.GetValues<ScoreField>())
            svc.AdjustScore(0, field, -5);

        // Assert
        var s = svc.Current.ActivePlayers[0].Scores;
        s.WorldCount.Should().Be(0);
        s.WorldVp.Should().Be(0);
        s.WorldBonusVp.Should().Be(0);
        s.DevCount.Should().Be(0);
        s.DevVp.Should().Be(0);
        s.DevBonusVp.Should().Be(0);
        s.VpChips.Should().Be(0);
        s.Goals.Should().Be(0);
        s.Settler2Pt.Should().Be(0);
        s.Settler4Pt.Should().Be(0);
    }

    // ── 4. Reset preserves names/colors ──────────────────────────────────────

    [Fact]
    public void Reset_ZerosScores_PreservesNamesColors()
    {
        // Arrange
        var svc = CreateService();
        svc.SetPlayerCount(3);

        svc.SetPlayerName(0, "Alice");
        svc.SetPlayerColor(0, "#f87171"); // valid palette colour (player 2 default)
        svc.AdjustScore(0, ScoreField.WorldVp, 7);
        svc.AdjustScore(0, ScoreField.VpChips, 4);

        // Act
        svc.Reset();

        // Assert
        var p0 = svc.Current.ActivePlayers[0];
        p0.Name.Should().Be("Alice");
        p0.Color.Should().Be("#f87171");
        p0.Scores.WorldVp.Should().Be(0);
        p0.Scores.VpChips.Should().Be(0);
        p0.Scores.TotalVp.Should().Be(0);
        svc.Current.PlayerCount.Should().Be(3);
    }

    // ── 5. SetPlayerCount increase adds defaults ──────────────────────────────

    [Fact]
    public void SetPlayerCount_Increase_AddsDefaults()
    {
        // Arrange
        var svc = CreateService();
        svc.SetPlayerCount(2);

        // Act
        svc.SetPlayerCount(4);

        // Assert
        var active = svc.Current.ActivePlayers;
        active.Should().HaveCount(4);
        active[2].Name.Should().Be("Spieler 3");
        active[3].Name.Should().Be("Spieler 4");
        active[2].Color.Should().Be(Player.DefaultColors[2]);
        active[3].Color.Should().Be(Player.DefaultColors[3]);
    }

    // ── 6. SetPlayerCount decrease preserves hidden data ─────────────────────

    [Fact]
    public void SetPlayerCount_Decrease_PreservesHiddenData()
    {
        // Arrange
        var svc = CreateService();
        svc.SetPlayerCount(5);
        svc.SetPlayerName(4, "Hidden");
        svc.AdjustScore(4, ScoreField.WorldVp, 9);

        // Act
        svc.SetPlayerCount(2); // player 4 is hidden

        // Assert — player 4 no longer active
        svc.Current.ActivePlayers.Should().HaveCount(2);

        // Act — restore
        svc.SetPlayerCount(5);

        // Assert — hidden data survives
        var p4 = svc.Current.ActivePlayers[4];
        p4.Name.Should().Be("Hidden");
        p4.Scores.WorldVp.Should().Be(9);
    }

    // ── 7. OnStateChanged fires after mutation ────────────────────────────────

    [Fact]
    public void OnStateChanged_FiresAfterMutation()
    {
        // Arrange
        var svc = CreateService();
        svc.SetPlayerCount(2);

        int fireCount = 0;
        svc.OnStateChanged += () => fireCount++;

        // Act
        svc.AdjustScore(0, ScoreField.VpChips, 1);

        // Assert
        fireCount.Should().Be(1);
    }

    // ── 8. Leadership: player with highest VP is identified ──────────────────

    [Fact]
    public void Leading_PlayerWithHighestVp_IsIdentified()
    {
        // Arrange
        var svc = CreateService();
        svc.SetPlayerCount(3);

        svc.AdjustScore(0, ScoreField.WorldVp, 10);
        svc.AdjustScore(1, ScoreField.WorldVp, 7);
        svc.AdjustScore(2, ScoreField.WorldVp, 5);

        // Act
        var players = svc.Current.ActivePlayers;
        int maxVp = players.Max(p => p.Scores.TotalVp);

        // Assert
        maxVp.Should().Be(10);
        players[0].Scores.TotalVp.Should().Be(maxVp);
        players[1].Scores.TotalVp.Should().BeLessThan(maxVp);
        players[2].Scores.TotalVp.Should().BeLessThan(maxVp);
    }

    // ── 9. Leadership: tied players all share max VP ─────────────────────────

    [Fact]
    public void Leading_TiedPlayers_AllShareMaxVp()
    {
        // Arrange
        var svc = CreateService();
        svc.SetPlayerCount(3);

        svc.AdjustScore(0, ScoreField.WorldVp, 8);
        svc.AdjustScore(1, ScoreField.WorldVp, 8);
        svc.AdjustScore(2, ScoreField.WorldVp, 3);

        // Act
        var players = svc.Current.ActivePlayers;
        int maxVp = players.Max(p => p.Scores.TotalVp);
        var leaders = players.Where(p => p.Scores.TotalVp == maxVp).ToList();

        // Assert
        maxVp.Should().Be(8);
        leaders.Should().HaveCount(2);
        leaders.Should().Contain(players[0]);
        leaders.Should().Contain(players[1]);
    }

    // ── 10. Leadership: no leader when all VP = 0 ────────────────────────────

    [Fact]
    public void Leading_NoLead_WhenAllVpZero()
    {
        // Arrange
        var svc = CreateService();
        svc.SetPlayerCount(3);
        // No scores adjusted — all VP remain at 0

        // Act
        var players = svc.Current.ActivePlayers;
        int maxVp = players.Max(p => p.Scores.TotalVp);
        // A "leader" is only meaningful when max > 0
        var leaders = maxVp > 0
            ? players.Where(p => p.Scores.TotalVp == maxVp).ToList()
            : [];

        // Assert
        maxVp.Should().Be(0);
        leaders.Should().BeEmpty();
    }

    // ── 11. VP-Pool: remaining chips = total - collected ─────────────────────

    [Fact]
    public void VpChipPool_Remaining_IsTotalMinusCollected()
    {
        // Arrange
        var svc = CreateService();
        svc.SetPlayerCount(3); // total = 3 × 15 = 45

        svc.AdjustScore(0, ScoreField.VpChips, 5);
        svc.AdjustScore(1, ScoreField.VpChips, 4);
        svc.AdjustScore(2, ScoreField.VpChips, 3); // collected = 12

        // Act
        var state = svc.Current;

        // Assert
        state.VpChipPoolTotal.Should().Be(45);
        state.VpChipPoolRemaining.Should().Be(33); // 45 - 12 = 33
    }

    // ── 12. VP-Pool: warning levels Normal / Warnung / Kritisch ─────────────

    [Fact]
    public void VpChipPool_WarningLevel_Normal_Warning_Critical()
    {
        // Helper: classify remaining fraction into a bucket
        static string Bucket(int remaining, int total)
        {
            double fraction = (double)remaining / total;
            if (fraction <= 0.20) return "Kritisch";
            if (fraction <= 0.40) return "Warnung";
            return "Normal";
        }

        var svc = CreateService();
        svc.SetPlayerCount(3); // total = 45

        // Case A: 18 collected → remaining 27 → 60% → Normal
        svc.AdjustScore(0, ScoreField.VpChips, 18);
        Bucket(svc.Current.VpChipPoolRemaining, svc.Current.VpChipPoolTotal).Should().Be("Normal");

        // Case B: 30 collected → remaining 15 → 33% → Warnung
        svc.AdjustScore(0, ScoreField.VpChips, 12); // 18+12=30
        Bucket(svc.Current.VpChipPoolRemaining, svc.Current.VpChipPoolTotal).Should().Be("Warnung");

        // Case C: 36 collected → remaining 9 → 20% → Kritisch
        svc.AdjustScore(0, ScoreField.VpChips, 6); // 30+6=36
        Bucket(svc.Current.VpChipPoolRemaining, svc.Current.VpChipPoolTotal).Should().Be("Kritisch");
    }

    // ── 13. Tile leader: player with most tiles is identified ────────────────

    [Fact]
    public void TileLeader_PlayerWithMostTiles_IsIdentified()
    {
        // Arrange
        var svc = CreateService();
        svc.SetPlayerCount(3);

        for (int i = 0; i < 6; i++) svc.AdjustScore(0, ScoreField.WorldCount, 1);
        for (int i = 0; i < 3; i++) svc.AdjustScore(0, ScoreField.DevCount, 1); // p0: 9
        for (int i = 0; i < 4; i++) svc.AdjustScore(1, ScoreField.WorldCount, 1); // p1: 4
        for (int i = 0; i < 2; i++) svc.AdjustScore(2, ScoreField.DevCount, 1);  // p2: 2

        // Act
        var players = svc.Current.ActivePlayers;
        int maxTiles = players.Max(p => p.Scores.TileTotal);

        // Assert
        maxTiles.Should().Be(9);
        players[0].Scores.TileTotal.Should().Be(maxTiles);
        players[1].Scores.TileTotal.Should().BeLessThan(maxTiles);
        players[2].Scores.TileTotal.Should().BeLessThan(maxTiles);
    }

    // ── 14. Tile leader: tied players are all returned ───────────────────────

    [Fact]
    public void TileLeader_Tied_AllLeadersReturned()
    {
        // Arrange
        var svc = CreateService();
        svc.SetPlayerCount(3);

        for (int i = 0; i < 5; i++) svc.AdjustScore(0, ScoreField.WorldCount, 1); // p0: 5
        for (int i = 0; i < 5; i++) svc.AdjustScore(1, ScoreField.DevCount, 1);   // p1: 5
        for (int i = 0; i < 2; i++) svc.AdjustScore(2, ScoreField.WorldCount, 1); // p2: 2

        // Act
        var players = svc.Current.ActivePlayers;
        int maxTiles = players.Max(p => p.Scores.TileTotal);
        var tileLeaders = players.Where(p => p.Scores.TileTotal == maxTiles).ToList();

        // Assert
        maxTiles.Should().Be(5);
        tileLeaders.Should().HaveCount(2);
        tileLeaders.Should().Contain(players[0]);
        tileLeaders.Should().Contain(players[1]);
    }

    // ── 15. Tile leader: warning levels Normal / Warnung / Kritisch ──────────

    [Fact]
    public void TileLeader_WarningLevels()
    {
        // Helper: classify tile count into a bucket
        static string TileBucket(int tiles)
        {
            if (tiles >= 13) return "Kritisch";
            if (tiles >= 10) return "Warnung";
            return "Normal";
        }

        // Assert threshold buckets directly
        TileBucket(5).Should().Be("Normal");
        TileBucket(11).Should().Be("Warnung");
        TileBucket(13).Should().Be("Kritisch");
    }

    // ── 16. End-of-game: triggers when any player reaches 15 tiles ───────────

    [Fact]
    public void EndOfGame_Triggers_WhenAnyPlayerReaches15Tiles()
    {
        // Arrange
        var svc = CreateService();
        svc.SetPlayerCount(2);

        // Act
        for (int i = 0; i < 10; i++) svc.AdjustScore(0, ScoreField.WorldCount, 1);
        for (int i = 0; i < 5; i++) svc.AdjustScore(0, ScoreField.DevCount, 1); // p0: 15

        // Assert
        svc.Current.ActivePlayers[0].Scores.TileTotal.Should().Be(15);
        svc.Current.EndOfGameTriggered.Should().BeTrue();
    }

    // ── 17. End-of-game: triggers when VP chip pool is empty ─────────────────

    [Fact]
    public void EndOfGame_Triggers_WhenVpChipPoolEmpty()
    {
        // Arrange
        var svc = CreateService();
        svc.SetPlayerCount(2); // total = 2 × 15 = 30

        // Act — drain pool across two players (15 + 15 = 30)
        for (int i = 0; i < 15; i++) svc.AdjustScore(0, ScoreField.VpChips, 1);
        for (int i = 0; i < 15; i++) svc.AdjustScore(1, ScoreField.VpChips, 1);

        // Assert
        svc.Current.VpChipPoolRemaining.Should().Be(0);
        svc.Current.EndOfGameTriggered.Should().BeTrue();
    }

    // ── 18. SetPlayerColor: taking another player's colour performs atomic swap ──

    [Fact]
    public void SetPlayerColor_TakingAnotherPlayersColor_SwapsThem()
    {
        // Arrange — use 5 active players so all slots are live
        var svc = CreateService();
        svc.SetPlayerCount(5);

        // Default: player 0 = "#22d3ee", player 1 = "#f87171"
        string colorA = svc.Current.ActivePlayers[0].Color; // "#22d3ee"
        string colorB = svc.Current.ActivePlayers[1].Color; // "#f87171"

        // Act — assign player 1's colour to player 0
        svc.SetPlayerColor(0, colorB);

        // Assert — swap occurred
        var players = svc.Current.ActivePlayers;
        players[0].Color.Should().Be(colorB);
        players[1].Color.Should().Be(colorA);

        // Assert palette invariant: no duplicates among all 5 slots
        var allColors = players.Select(p => p.Color).ToList();
        allColors.Should().OnlyHaveUniqueItems();
        allColors.Should().BeEquivalentTo(PlayerPalette.Colors);
    }

    // ── 19. SetPlayerColor: assigning the same colour is a no-op ────────────

    [Fact]
    public void SetPlayerColor_SameColor_DoesNothing()
    {
        // Arrange
        var svc = CreateService();
        svc.SetPlayerCount(2);

        string original = svc.Current.ActivePlayers[0].Color;

        int eventCount = 0;
        svc.OnStateChanged += () => eventCount++;

        // Act — set the colour the player already holds
        svc.SetPlayerColor(0, original);

        // Assert — colour unchanged, no event fired
        svc.Current.ActivePlayers[0].Color.Should().Be(original);
        eventCount.Should().Be(0);
    }

    // ── 18. Kugelschiff: 4-Pt tiles are worth double VP vs 2-Pt tiles ────────

    [Fact]
    public void Kugelschiff_4PtFlachen_AreWorthDoubleVp()
    {
        // Arrange — baseline player with no Settler tiles
        var svc = CreateService();
        svc.SetPlayerCount(2);
        int baselineVp = svc.Current.ActivePlayers[0].Scores.TotalVp;

        // Act A — set Settler4Pt = 3 → contributes 3 × 2 = 6 VP
        svc.AdjustScore(0, ScoreField.Settler4Pt, 3);
        int vpWith4Pt = svc.Current.ActivePlayers[0].Scores.TotalVp;

        // Assert A — 6 more VP than baseline
        (vpWith4Pt - baselineVp).Should().Be(6);

        // Act B — reset and set Settler2Pt = 3 → contributes 3 × 1 = 3 VP
        svc.Reset();
        svc.AdjustScore(0, ScoreField.Settler2Pt, 3);
        int vpWith2Pt = svc.Current.ActivePlayers[0].Scores.TotalVp;

        // Assert B — 3 more VP than baseline; ratio 4Pt:2Pt = 2:1
        (vpWith2Pt - baselineVp).Should().Be(3);
        (vpWith4Pt - baselineVp).Should().Be((vpWith2Pt - baselineVp) * 2);
    }

    // ── 20. SetPlayerColor: invalid colour logs exactly one warning ──────────

    [Fact]
    public void SetPlayerColor_InvalidColor_LogsWarning()
    {
        // Arrange
        var logger = new CapturingLogger<InMemoryGameStateService>();
        var svc = CreateService(logger);
        svc.SetPlayerCount(2);

        const string badColor = "#badc0l0r";

        // Act
        svc.SetPlayerColor(0, badColor);

        // Assert — exactly one warning entry mentioning the bad colour
        var warnings = logger.Entries
            .Where(e => e.Level == LogLevel.Warning)
            .ToList();

        warnings.Should().HaveCount(1);
        warnings[0].Message.Should().Contain(badColor);

        // State must be unchanged
        svc.Current.ActivePlayers[0].Color.Should().NotBe(badColor);
    }
}
