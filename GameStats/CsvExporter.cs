using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

namespace GameStats;

public class CsvExporter
{
    public void Export(string path, List<Player> players)
    {
        List<string> lines = new List<string>();
        lines.Add("Id,Username,HoursPlayed,HighScore");

        foreach (Player p in players)
        {
            string hours = p.HoursPlayed.ToString(CultureInfo.InvariantCulture);
            lines.Add(p.Id + "," + p.Username + "," + hours + "," + p.HighScore);
        }
        File.WriteAllLines(path, lines);
    }
}