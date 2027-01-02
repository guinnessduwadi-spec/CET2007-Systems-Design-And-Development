using GameStats;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GameStats.Tests;

[TestClass]
public class PlayerTests
{
    private static PlayerManager Sample()
    {
        var m = new PlayerManager();
        m.Add(new Player(2, "Sita", 5, 300));
        m.Add(new Player(1, "Ram", 10, 100));
        return m;
    }

    [TestMethod]
    public void UpdateStats_AddsHoursAndKeepsBestScore()
    {
        var p = new Player(1, "Ram", 2, 500);
        p.UpdateStats(3, 100);
        Assert.AreEqual(5, p.HoursPlayed);
        Assert.AreEqual(500, p.HighScore);
    }

    [TestMethod]
    public void Add_DuplicateId_Throws() =>
        Assert.ThrowsExactly<InvalidOperationException>(() => Sample().Add(new Player(1, "Hari")));

    [TestMethod]
    public void FindById_ReturnsCorrectPlayer() => Assert.AreEqual("Ram", Sample().FindById(1)?.Username);

    [TestMethod]
    public void FindByUsername_IgnoresCase() => Assert.AreEqual(2, Sample().FindByUsername("sita")?.Id);

    [TestMethod]
    public void BubbleSort_PutsHighestScoreFirst() =>
        Assert.AreEqual("Sita", new ScoreBubbleSort().Sort(Sample().GetAll())[0].Username);

    [TestMethod]
    public void SaveThenLoad_KeepsData()
    {
        var path = Path.GetTempFileName();
        Sample().Save(path);
        var loaded = new PlayerManager();
        loaded.Load(path);
        Assert.AreEqual(300, loaded.FindById(2)?.HighScore);
        File.Delete(path);
    }
}