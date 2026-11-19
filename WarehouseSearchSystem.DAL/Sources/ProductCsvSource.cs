using System.Globalization;
using WarehouseSearchSystem.Domain.Entities;
using WarehouseSearchSystem.DAL;

namespace WarehouseSearchSystem.DAL.Sources;

// Reads products from a text file.
// The file path is passed in when the object is created.
public class ProductCsvSource : ISource<Product>
{
    // Separator between values on one line (ASSUMED: ';').
    private const char Separator = ';';

    // Number of values on one line (ASSUMED: Id, Name, Category, Price, Quantity).
    private const int ExpectedColumns = 5;

    private readonly string filePath;

    public ProductCsvSource(string filePath)
    {
        this.filePath = filePath;
    }

    // Returns the path to the file this source reads.
    public string FilePath()
    {
        return filePath;
    }

    // Turns one line of text into a Product.
    public Product Parse(string line)
    {
        // Split the line into parts. Example: "1;Plate;Dishes;25.5;10" gives 5 parts.
        string[] parts = line.Split(Separator);

        if (parts.Length != ExpectedColumns)
        {
            throw new DaoException($"Wrong number of columns ({parts.Length}) in line: {line}");
        }

        // Remove extra spaces around each value.
        string idText = parts[0].Trim();
        string name = parts[1].Trim();
        string category = parts[2].Trim();
        string priceText = parts[3].Trim();
        string quantityText = parts[4].Trim();

        // Convert text to numbers. TryParse returns false if the conversion fails.
        if (!int.TryParse(idText, out int id))
        {
            throw new DaoException($"Invalid Id '{idText}' in line: {line}");
        }

        if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price))
        {
            throw new DaoException($"Invalid Price '{priceText}' in line: {line}");
        }

        if (!int.TryParse(quantityText, out int quantity))
        {
            throw new DaoException($"Invalid Quantity '{quantityText}' in line: {line}");
        }

        // Name and Category must not be empty.
        if (name.Length == 0 || category.Length == 0)
        {
            throw new DaoException($"Name or Category is empty in line: {line}");
        }

        // Create the Product object from the converted values.
        return new Product
        {
            Id = id,
            Name = name,
            Category = category,
            Price = price,
            Quantity = quantity
        };
    }
}