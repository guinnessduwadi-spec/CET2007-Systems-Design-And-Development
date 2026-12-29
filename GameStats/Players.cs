using System;
using System.Collections.Generic;
using System.Text;

namespace GameStats;

public class Person
{
    public int Id { get; }
    public string Username { get; }

    public Person(int id, string username)
    {
        if (id <= 0 || string.IsNullOrWhiteSpace(username) || username.Contains(','))
        {
            throw new ArgumentException("ID must be above 0 and username cannot be empty or have commas.");
        }

        Id = id;
        Username = username;
    }

    public virtual string Describe()
    {
        return Id + ": " + Username;
    }
}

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
            throw new ArgumentException("Hours and score must be normal positive numbers or zero.");
        }

        HoursPlayed = HoursPlayed + hours;

        // only keep the score if it's a new best
        if (score > HighScore)
        {
            HighScore = score;
        }
    }

    public override string Describe()
    {
        return base.Describe() + " | Hours: " + HoursPlayed + " | High score: " + HighScore;
    }
}