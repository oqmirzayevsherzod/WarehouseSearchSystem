using System.IO;
using WarehouseSearchSystem.DAL.Sources;
using WarehouseSearchSystem.Domain.Entities;

namespace WarehouseSearchSystem.DAL.DAO;

// Reads all products from the data source.
public class ProductDao : IProductDao
{
    private readonly ISource<Product> source;

    // The source (file reader) is passed in from outside.
    public ProductDao(ISource<Product> source)
    {
        this.source = source;
    }

    // Returns all products from the file.
    public List<Product> GetAll()
    {
        var products = new List<Product>();
        string path = source.FilePath();

        try
        {
            using StreamReader reader = new StreamReader(path);

            // Skip the first line (header). The course example does this.
            reader.ReadLine();

            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                // Ignore empty lines.
                if (line.Trim().Length == 0)
                {
                    continue;
                }

                products.Add(source.Parse(line));
            }
        }
        catch (FileNotFoundException ex)
        {
            throw new DaoException($"File not found: {path}", ex);
        }
        catch (IOException ex)
        {
            throw new DaoException($"Cannot read file: {path}", ex);
        }

        return products;
    }
}