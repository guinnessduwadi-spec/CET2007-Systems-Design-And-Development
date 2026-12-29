using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace GameStats;

public class PlayerManager
{
    private List<Player> players = new List<Player>();

    public List<Player> GetAll()
    {
        return players;
    }

    public void Add(Player player)
    {
        foreach (Player p in players)
        {
            if (p.Id == player.Id || p.Username.ToLower() == player.Username.ToLower())
            {
                throw new InvalidOperationException("That ID or username is already taken.");
            }
        }

        players.Add(player);
    }

    // linear search
    public Player? FindByUsername(string name)
    {
        foreach (Player p in players)
        {
            if (p.Username.ToLower() == name.ToLower())
            {
                return p;
            }
        }
        return null;
    }

    // binary search, the list has to be sorted by ID first
    public Player? FindById(int id)
    {
        List<Player> sorted = players.OrderBy(p => p.Id).ToList();
        int low = 0;
        int high = sorted.Count - 1;

        while (low <= high)
        {
            int middle = (low + high) / 2;

            if (sorted[middle].Id == id)
            {
                return sorted[middle];
            }

            if (sorted[middle].Id < id)
            {
                low = middle + 1;
            }
            else
            {
                high = middle - 1;
            }
        }
        return null;
    }

    public void Save(string path)
    {
        string json = JsonSerializer.Serialize(players);
        File.WriteAllText(path, json);
    }

    public string Load(string path)
    {
        if (!File.Exists(path))
        {
            return "No save file yet.";
        }

        try
        {
            string json = File.ReadAllText(path);
            List<Player> loaded = JsonSerializer.Deserialize<List<Player>>(json)!;

            players.Clear();
            foreach (Player p in loaded)
            {
                Add(p);
            }
            return "Players loaded.";
        }
        catch (Exception ex)
        {
            players.Clear();
            File.Copy(path, path + ".bak", true); // backup so we don't lose it
            return "Could not load the save file: " + ex.Message;
        }
    }
}