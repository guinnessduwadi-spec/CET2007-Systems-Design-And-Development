using System;
using System.Collections.Generic;
using System.Text;

namespace GameStats;

public class MostActiveReport : Report
{
    protected override string Title => "Most Active";
    protected override ISortStrategy Sorter => new HoursSort();
}