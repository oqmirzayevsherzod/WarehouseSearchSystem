namespace WarehouseSearchSystem.Controller;

// Holds one user command after it has been split into parts.
// Example: "cost 400 1000" becomes Command = "cost" and Parameters = ["400", "1000"].
public class Request
{
    // Creates a request with the command name and its parameters.
    public Request(string command, string[] parameters)
    {
        Command = command;
        Parameters = parameters;
    }

    // The command name, for intstance "find", "cost" or "exit".
    public string Command { get; }

    // The values that come after the command.
    public string[] Parameters { get; }
}