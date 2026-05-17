using RFTG.Web.State;

namespace RFTG.Tests;

public class GameStateServiceTests
{
    // ── 1. TotalVp calculation ────────────────────────────────────────────────

    [Fact]
    public void TotalVp_Calculation_SumsAllFieldsCorrectly()
    {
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

        // 5+2+4+1+3+2+2+2 = 21
        Assert.Equal(21, svc.Current.ActivePlayers[0].Scores.TotalVp);
    }

    // ── 2. Tile limit ─────────────────────────────────────────────────────────

    [Fact]
    public void Tiles_CanExceed15_NoHardCap()
    {
        var svc = new InMemoryGameStateService();
        svc.SetPlayerCount(2);

        // Reach exactly 15 — end-of-game should trigger
        for (int i = 0; i < 10; i++) svc.AdjustScore(0, ScoreField.WorldCount, 1);
        for (int i = 0; i < 5;  i++) svc.AdjustScore(0, ScoreField.DevCount,   1);

        var scores = svc.Current.ActivePlayers[0].Scores;
        Assert.Equal(15, scores.TileTotal);
        Assert.True(svc.Current.EndOfGameTriggered);

        // Continue adding tiles past 15 — no cap, state accepts it
        svc.AdjustScore(0, ScoreField.WorldCount, 1);
        Assert.Equal(11, scores.WorldCount);
        Assert.Equal(16, scores.TileTotal);

        svc.AdjustScore(0, ScoreField.DevCount, 1);
        Assert.Equal(6,  scores.DevCount);
        Assert.Equal(17, scores.TileTotal);

        // EndOfGameTriggered remains true
        Assert.True(svc.Current.EndOfGameTriggered);
    }

    // ── 3. Minimum clamp ─────────────────────────────────────────────────────

    [Fact]
    public void Minimum_Clamps_BelowZero_ToZero()
    {
        var svc = new InMemoryGameStateService();
        svc.SetPlayerCount(2);

        foreach (ScoreField field in Enum.GetValues<ScoreField>())
            svc.AdjustScore(0, field, -5);

        var s = svc.Current.ActivePlayers[0].Scores;
        Assert.Equal(0, s.WorldCount);
        Assert.Equal(0, s.WorldVp);
        Assert.Equal(0, s.WorldBonusVp);
        Assert.Equal(0, s.DevCount);
        Assert.Equal(0, s.DevVp);
        Assert.Equal(0, s.DevBonusVp);
        Assert.Equal(0, s.VpChips);
        Assert.Equal(0, s.Goals);
        Assert.Equal(0, s.Settler2Pt);
        Assert.Equal(0, s.Settler4Pt);
    }

    // ── 4. Reset preserves names/colors ──────────────────────────────────────

    [Fact]
    public void Reset_ZerosScores_PreservesNamesColors()
    {
        var svc = new InMemoryGameStateService();
        svc.SetPlayerCount(3);

        svc.SetPlayerName(0, "Alice");
        svc.SetPlayerColor(0, "#ff0000");
        svc.AdjustScore(0, ScoreField.WorldVp,  7);
        svc.AdjustScore(0, ScoreField.VpChips,  4);

        svc.Reset();

        var p0 = svc.Current.ActivePlayers[0];
        Assert.Equal("Alice",   p0.Name);
        Assert.Equal("#ff0000", p0.Color);
        Assert.Equal(0, p0.Scores.WorldVp);
        Assert.Equal(0, p0.Scores.VpChips);
        Assert.Equal(0, p0.Scores.TotalVp);
        Assert.Equal(3, svc.Current.PlayerCount);
    }

    // ── 5. SetPlayerCount increase adds defaults ──────────────────────────────

    [Fact]
    public void SetPlayerCount_Increase_AddsDefaults()
    {
        var svc = new InMemoryGameStateService();
        svc.SetPlayerCount(2);
        svc.SetPlayerCount(4);

        var active = svc.Current.ActivePlayers;
        Assert.Equal(4, active.Count);
        Assert.Equal("Spieler 3", active[2].Name);
        Assert.Equal("Spieler 4", active[3].Name);
        Assert.Equal(Player.DefaultColors[2], active[2].Color);
        Assert.Equal(Player.DefaultColors[3], active[3].Color);
    }

    // ── 6. SetPlayerCount decrease preserves hidden data ─────────────────────

    [Fact]
    public void SetPlayerCount_Decrease_PreservesHiddenData()
    {
        var svc = new InMemoryGameStateService();
        svc.SetPlayerCount(5);

        svc.SetPlayerName(4, "Hidden");
        svc.AdjustScore(4, ScoreField.WorldVp, 9);

        svc.SetPlayerCount(2); // player 4 is hidden
        Assert.Equal(2, svc.Current.ActivePlayers.Count);

        svc.SetPlayerCount(5); // restore
        var p4 = svc.Current.ActivePlayers[4];
        Assert.Equal("Hidden", p4.Name);
        Assert.Equal(9, p4.Scores.WorldVp);
    }

    // ── 7. OnStateChanged fires after mutation ────────────────────────────────

    [Fact]
    public void OnStateChanged_FiresAfterMutation()
    {
        var svc = new InMemoryGameStateService();
        svc.SetPlayerCount(2);

        int fireCount = 0;
        svc.OnStateChanged += () => fireCount++;

        svc.AdjustScore(0, ScoreField.VpChips, 1);

        Assert.Equal(1, fireCount);
    }
}
