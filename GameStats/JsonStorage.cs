using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace GameStats;

public class JsonStorage
{
    public void Write(string path, List<Player> players)
    {
        File.WriteAllText(path, JsonSerializer.Serialize(players));
    }

    public List<Player> Read(string path)
    {
        return JsonSerializer.Deserialize<List<Player>>(File.ReadAllText(path))!;
    }
}