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
        // "find <type> <value>" searches products.
        if (request.Command == "find")
        {
            if (request.Parameters.Length < 2)
            {
                return "Error: use find <category|id|name|price> <value>.";
            }

            string type = request.Parameters[0];

            if (type == "category")
            {
                return FormatProducts(productService.FindByCategory(request.Parameters[1]));
            }

            if (type == "id")
            {
                if (!int.TryParse(request.Parameters[1], out int id))
                {
                    return "Error: id must be a whole number.";
                }

                var product = productService.FindById(id);
                return product == null
                    ? "No products found."
                    : FormatProducts(new List<Product> { product });
            }

            if (type == "name")
            {
                return FormatProducts(productService.FindByName(request.Parameters[1]));
            }

            if (type == "price")
            {
                if (request.Parameters.Length < 3
                    || !decimal.TryParse(request.Parameters[1], out decimal min)
                    || !decimal.TryParse(request.Parameters[2], out decimal max))
                {
                    return "Error: use find price <min> <max>.";
                }

                return FormatProducts(productService.FindByPriceRange(min, max));
            }

            return "Error: unknown search type.";
        }

        // "help" shows the list of commands.
        if (request.Command == "help")
        {
            return "Commands:\n" +
                   "  find category <name>\n" +
                   "  find id <number>\n" +
                   "  find name <text>\n" +
                   "  find price <min> <max>\n" +
                   "  all [id|name|price]\n" +
                   "  exit";
        }

        // "all" shows every product. Optional sort: id, name or price.
        if (request.Command == "all")
        {
            string sortBy = request.Parameters.Length > 0 ? request.Parameters[0] : "id";
            return FormatProducts(productService.GetSorted(sortBy));
        }

        // "exit" ends the program. The View will check for this.
        if (request.Command == "exit")
        {
            return "exit";
        }

        return "Error: unknown command.";
    }

    // Turns a list of products into text, one product per line.
    private static string FormatProducts(List<Product> products)
    {
        if (products.Count == 0)
        {
            return "No products found.";
        }

        return string.Join(Environment.NewLine,
            products.Select(p => $"{p.Id} {p.Name} {p.Category} {p.Price} {p.Quantity}"));
    }
}