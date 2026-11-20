using System;
using System.Linq;

namespace WarehouseSearchSystem.Controller;

// Turns the text typed by the user into a Request.
public class Controller
{
    // Splits the text into a command and parameters.
    public Request GetRequest(string input)
    {
        // Empty or spaces only: no command.
        if (string.IsNullOrWhiteSpace(input))
        {
            return new Request(string.Empty, Array.Empty<string>());
        }

        // Remove extra spaces, then split by spaces.
        string[] words = input.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        // The first word is the command. The rest are parameters.
        string command = words[0];
        string[] parameters = words.Skip(1).ToArray();

        return new Request(command, parameters);
    }
}