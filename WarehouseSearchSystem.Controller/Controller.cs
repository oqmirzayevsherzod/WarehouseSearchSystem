using System;
using System.Linq;
using WarehouseSearchSystem.Domain.Entities;
using WarehouseSearchSystem.Service.Services;

namespace WarehouseSearchSystem.Controller;

// Turns user text into a Request and runs the command.
public class Controller
{
    private readonly IProductService productService;

    // The service is given from outside.
    public Controller(IProductService productService)
    {
        this.productService = productService;
    }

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

    // Runs the command and returns the result as text.
    public string Execute(Request request)
    {
        // "find" needs a search type and a value, for example "find category plate".
        if (request.Command == "find")
        {
            if (request.Parameters.Length < 2)
            {
                return "Error: use find <category> <value>.";
            }

            string type = request.Parameters[0];
            string value = request.Parameters[1];

            if (type != "category")
            {
                return "Error: unknown search type.";
            }

            var products = productService.FindByCategory(value);

            if (products.Count == 0)
            {
                return "No products found.";
            }

            return string.Join(Environment.NewLine, products.Select(p => $"{p.Id} {p.Name} {p.Category} {p.Price} {p.Quantity}"));
        }

        // "exit" ends the program. The View will check for this.
        if (request.Command == "exit")
        {
            return "exit";
        }

        return "Error: unknown command.";
    }
}