using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseSearchSystem.Domain.Entities;
using WarehouseSearchSystem.Service.Services;

namespace WarehouseSearchSystem.Controller;

// Turns user text into a Request and runs the command.
public class Controller
{
    private readonly IProductService productService;

    // Maps each command name to the method that handles it.
    private readonly Dictionary<string, Func<Request, string>> commands;

    // The service is given from outside.
    public Controller(IProductService productService)
    {
        this.productService = productService;

        // To add a new command, add one line here.
        commands = new Dictionary<string, Func<Request, string>>
        {
            { "find", FindProducts },
            { "all", ShowAll },
            { "help", ShowHelp },
            { "exit", request => "exit" }
        };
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
        // Empty input: nothing to run.
        if (string.IsNullOrEmpty(request.Command))
        {
            return "Type a command, or help to see the list.";
        }

        // If the command is in the dictionary, run its method.
        if (commands.TryGetValue(request.Command, out var handler))
        {
            return handler(request);
        }

        return $"Error: unknown command \"{request.Command}\". Type help to see the commands.";
    }

    // Handles "find <type> <value>".
    private string FindProducts(Request request)
    {
        if (request.Parameters.Length < 2)
        {
            return "Error: missing value. Example: find category dishes";
        }

        string type = request.Parameters[0];
        string value = request.Parameters[1];

        if (type == "category")
        {
            if(!productService.IsCategorySupported(value))
            {
                return "Category not supported.";
            }
            
            var products = productService.FindByCategory(value);
            
            if(products.Count == 0)
            {
                return $"No items found";
            }
            
            return FormatProducts(products);
        }

        if (type == "id")
        {
            if (!int.TryParse(value, out int id))
            {
                return "Error: id must be a whole number. Example: find id 2";
            }

            var product = productService.FindById(id);
            return product == null
                ? "No products found."
                : FormatProducts(new List<Product> { product });
        }

        if (type == "name")
        {
            return FormatProducts(productService.FindByName(value));
        }

        if (type == "price")
        {
            if (request.Parameters.Length < 3
                || !decimal.TryParse(value, out decimal min)
                || !decimal.TryParse(request.Parameters[2], out decimal max))
            {
                return "Error: use find price <min> <max>. Example: find price 10 50";
            }

            return FormatProducts(productService.FindByPriceRange(min, max));
        }

        return $"Error: unknown search type \"{type}\". Use category, id, name or price. Example: find name plate";
    }

    // Handles "all [id|name|price]".
    private string ShowAll(Request request)
    {
        string sortBy = request.Parameters.Length > 0
            ? request.Parameters[0].ToLower()
            : "id";

        if (sortBy != "id" && sortBy != "name" && sortBy != "price")
        {
            return $"Error: unknown sort option \"{sortBy}\". Use: all, all id, all name or all price.";
        }

        return FormatProducts(productService.GetSorted(sortBy));
    }

    // Handles "help".
    private string ShowHelp(Request request)
    {
        return "Commands:\n" +
               "  find category <name>\n" +
               "  find id <number>\n" +
               "  find name <text>\n" +
               "  find price <min> <max>\n" +
               "  all [id|name|price]\n" +
               "  exit";
    }

    // Turns a list of products into text, one product per line.
    // Turns a list of products into a table with a header row.
    private static string FormatProducts(List<Product> products)
    {
        if (products.Count == 0)
        {
            return "No products found.";
        }

        // Header row: the name of each column.
        string header = "ID".PadRight(5)
                        + "Name".PadRight(12)
                        + "Category".PadRight(14)
                        + "Price".PadRight(8)
                        + "Quantity";

        // One row per product. PadRight adds spaces so the columns line up.
        var rows = products.Select(p =>
            p.Id.ToString().PadRight(5)
            + p.Name.PadRight(12)
            + p.Category.PadRight(14)
            + p.Price.ToString().PadRight(8)
            + p.Quantity.ToString());

        // Put the header first, then all the rows.
        return string.Join(Environment.NewLine, new[] { header }.Concat(rows));
    }
}