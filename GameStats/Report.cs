using System;
using System.Collections.Generic;
using System.Text;

namespace GameStats;

// each report picks its own title and sort
public abstract class Report
{
    protected abstract string Title { get; }
    protected abstract ISortStrategy Sorter { get; }

    public void Show(List<Player> players)
    {
        Console.WriteLine("--- " + Title + " ---");
        foreach (Player p in Sorter.Sort(players))
        {
            Console.WriteLine(p.Describe());
        }
    }
}