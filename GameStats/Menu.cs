using System;
using System.Collections.Generic;
using System.Text;

namespace GameStats;
public class Menu
{
    private PlayerManager manager = new PlayerManager();

    public void Run()
    {
        // load saved players when the program starts
        Say(manager.Load("players.json"));
        string choice = "";

        // keep showing the menu until the user picks 0
        while (choice != "0")
        {
            Console.WriteLine("\n1. Add player\n2. Update stats\n3. Search by ID\n4. Search by username");
            Console.WriteLine("5. Top scores\n6. Most active\n7. Export report\n0. Exit");
            choice = Input.Text("Choice");

            
            try
            {
                if (choice == "1") AddPlayer();
                else if (choice == "2") UpdatePlayer();
                else if (choice == "3") Show(manager.FindById(Input.Number("ID")));
                else if (choice == "4") Show(manager.FindByUsername(Input.Text("Username")));
                else if (choice == "5") new TopScoresReport().Show(manager.GetAll());
                else if (choice == "6") new MostActiveReport().Show(manager.GetAll());
                else if (choice == "7")
                {
                    new CsvExporter().Export("report.csv", manager.GetAll());
                    Say("Saved report.csv");
                }
                else if (choice != "0") Console.WriteLine("Invalid choice.");
            }
            catch (Exception ex)
            {
                Say("Error: " + ex.Message);
            }
        }
        Say("Goodbye!");
    }

    // asks for details, adds the player, then saves
    private void AddPlayer()
    {
        int id = Input.Number("New ID");
        string name = Input.Text("Username");
        manager.Add(new Player(id, name));
        manager.Save("players.json");
        Say("Added " + name);
    }

    // adds hours and a new score to an existing player
    private void UpdatePlayer()
    {
        Player? player = manager.FindById(Input.Number("ID"));

        if (player == null)
        {
            Show(player);
            return;
        }

        player.UpdateStats(Input.Decimal("Hours to add"), Input.Number("Latest score"));
        manager.Save("players.json");
        Say("Updated " + player.Username);
    }

    // prints one player, or a message if not found
    private void Show(Player? player)
    {
        if (player == null) Console.WriteLine("Player not found.");
        else Console.WriteLine(player.Describe());
    }

    // shows a message and also writes it to the log
    private void Say(string message)
    {
        Console.WriteLine(message);
        Logger.Instance.Log(message);
    }
}