using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using WarehouseSearchSystem.DAL;
using WarehouseSearchSystem.Domain.Entities;

namespace WarehouseSearchSystem.DAL.DAO;

// Reads products from a JSON file.
public class ProductJsonDao : IProductDao
{
    private readonly string filePath;

    public ProductJsonDao(string filePath)
    {
        this.filePath = filePath;
    }

    // Reads the whole file and returns all products.
    public List<Product> GetAll()
    {
        try
        {
            string json = File.ReadAllText(filePath);

            // Accept "name" and "Name" both.
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var products = JsonSerializer.Deserialize<List<Product>>(json, options);

            return products ?? new List<Product>();
        }
        catch (FileNotFoundException ex)
        {
            throw new DaoException($"File not found: {filePath}", ex);
        }
        catch (JsonException ex)
        {
            throw new DaoException($"Invalid JSON in file: {filePath}", ex);
        }
        catch (IOException ex)
        {
            throw new DaoException($"Cannot read file: {filePath}", ex);
        }
    }
}