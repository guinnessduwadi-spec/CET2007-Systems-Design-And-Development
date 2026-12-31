using System;
using System.Collections.Generic;
using System.Text;

namespace GameStats;

// Singleton pattern: the whole program shares one logger
public sealed class Logger
{
    public static Logger Instance { get; } = new();
    private Logger() { }

    public void Log(string message)
    {
        try
        {
            File.AppendAllText("log.txt", $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}{Environment.NewLine}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine("Warning: could not write to the log.");
        }
    }
}