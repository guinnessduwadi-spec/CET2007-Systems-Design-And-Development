using System;
using System.Collections.Generic;
using System.Text;

namespace GameStats;

public class TopScoresReport : Report
{
    protected override string Title => "Top Scores";
    protected override ISortStrategy Sorter => new ScoreBubbleSort();
}