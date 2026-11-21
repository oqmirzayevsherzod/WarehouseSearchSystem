using System;

namespace WarehouseSearchSystem.View;

// Shows text on the screen and reads what the user types.
public class ConsoleView : IView
{
    // Shows the program name, version, date, developer info and menu.
    public void ShowWelcome()
    {
        Console.WriteLine("Warehouse Search System - Tableware and Household Goods");
        Console.WriteLine("Version: 1.0");
        Console.WriteLine("Created: 2026-11-20");
        Console.WriteLine("Developer: Sherzod Oqmirzayev");
        Console.WriteLine("Email: okhmirzayev@gmail.com");
        Console.WriteLine();
        ShowMenu();
    }

    // Shows the list of commands.
    public void ShowMenu()
    {
        Console.WriteLine("Commands:");
        Console.WriteLine("  find category <name>   - find products by category");
        Console.WriteLine("  exit                   - close the program");
        Console.WriteLine();
    }

    // Shows a short prompt and reads one line.
    public string ReadInput()
    {
        Console.Write("> ");
        return Console.ReadLine() ?? string.Empty;
    }

    // Shows a result on the screen.
    public void Show(string text)
    {
        Console.WriteLine(text);
    }
}