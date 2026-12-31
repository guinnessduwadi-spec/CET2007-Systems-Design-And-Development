using System;
using System.Collections.Generic;
using System.Text;

namespace GameStats;

// Strategy pattern: each sorting method has its class.
public interface ISortStrategy
{
    List<Player> Sort(List<Player> players);
}

// manual bubble sort, highest score first
public class ScoreBubbleSort : ISortStrategy
{
    public List<Player> Sort(List<Player> players)
    {
        var list = new List<Player>(players);
        for (int i = 0; i < list.Count - 1; i++)
            for (int j = 0; j < list.Count - 1 - i; j++)
                if (list[j].HighScore < list[j + 1].HighScore)
                    (list[j], list[j + 1]) = (list[j + 1], list[j]);
        return list;
    }
}

// built-in sort, to compare with the manual one
public class HoursSort : ISortStrategy
{
    public List<Player> Sort(List<Player> players) =>
        players.OrderByDescending(p => p.HoursPlayed).ToList();
}