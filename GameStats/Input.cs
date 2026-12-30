using System;
using System.Collections.Generic;
using System.Text;

namespace GameStats;

public static class Input
{
    public static string Text(string question)
    {
        Console.Write(question + ": ");
        return Console.ReadLine() ?? "0";
    }

    public static int Number(string question)
    {
        return int.Parse(Text(question));
    }

    public static double Decimal(string question)
    {
        return double.Parse(Text(question));
    }
}