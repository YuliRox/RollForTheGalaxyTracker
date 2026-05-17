using AwesomeAssertions;
using RFTG.Web.State;

namespace RFTG.Tests;

public class GameStateServiceTests
{
    // ── 1. TotalVp calculation ────────────────────────────────────────────────

    [Fact]
    public void TotalVp_Calculation_SumsAllFieldsCorrectly()
    {
        // Arrange
        var svc = new InMemoryGameStateService();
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
        var svc = new InMemoryGameStateService();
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
        var svc = new InMemoryGameStateService();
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
        var svc = new InMemoryGameStateService();
        svc.SetPlayerCount(3);

        svc.SetPlayerName(0, "Alice");
        svc.SetPlayerColor(0, "#ff0000");
        svc.AdjustScore(0, ScoreField.WorldVp, 7);
        svc.AdjustScore(0, ScoreField.VpChips, 4);

        // Act
        svc.Reset();

        // Assert
        var p0 = svc.Current.ActivePlayers[0];
        p0.Name.Should().Be("Alice");
        p0.Color.Should().Be("#ff0000");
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
        var svc = new InMemoryGameStateService();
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
        var svc = new InMemoryGameStateService();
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
        var svc = new InMemoryGameStateService();
        svc.SetPlayerCount(2);

        int fireCount = 0;
        svc.OnStateChanged += () => fireCount++;

        // Act
        svc.AdjustScore(0, ScoreField.VpChips, 1);

        // Assert
        fireCount.Should().Be(1);
    }
}
