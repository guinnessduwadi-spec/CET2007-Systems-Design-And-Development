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