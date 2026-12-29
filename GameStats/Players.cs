using System;
using System.Collections.Generic;
using System.Text;

namespace GameStats;

public class Player : Person
{
    public double HoursPlayed { get; private set; }
    public int HighScore { get; private set; }

    public Player(int id, string username, double hoursPlayed = 0, int highScore = 0) : base(id, username)
    {
        UpdateStats(hoursPlayed, highScore);
    }

    public void UpdateStats(double hours, int score)
    {
        if (!double.IsFinite(hours) || hours < 0 || score < 0)
        {
            throw new ArgumentException("Hours and score must be zero or more.");
        }
        HoursPlayed = HoursPlayed + hours;
        if (score > HighScore) HighScore = score;
    }

    public override string Describe()
    {
        return base.Describe() + " | Hours: " + HoursPlayed + " | High score: " + HighScore;
    }
}