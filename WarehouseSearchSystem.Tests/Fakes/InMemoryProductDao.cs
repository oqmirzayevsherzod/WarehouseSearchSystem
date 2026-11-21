using System.Collections.Generic;
using WarehouseSearchSystem.DAL.DAO;
using WarehouseSearchSystem.Domain.Entities;

namespace WarehouseSearchSystem.Tests.Fakes;

// A fake DAO that keeps products in memory.
public class InMemoryProductDao : IProductDao
{
    private readonly List<Product> products;

    public InMemoryProductDao(List<Product> products)
    {
        // Copy the list so the test data cannot change from outside.
        this.products = new List<Product>(products);
    }

    // Returns a copy of all products.
    public List<Product> GetAll()
    {
        return new List<Product>(products);
    }
}