using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseSearchSystem.DAL;
using WarehouseSearchSystem.DAL.DAO;
using WarehouseSearchSystem.Domain.Entities;
using WarehouseSearchSystem.Service;

namespace WarehouseSearchSystem.Service.Services;

// Business logic for products. Gets data from the DAO layer.
public class ProductService : IProductService
{
    private readonly IProductDao productDao;

    // The factory is given from outside. The service asks it for a DAO.
    public ProductService(IProductDaoFactory daoFactory)
    {
        productDao = daoFactory.Create();
    }

    // Returns all products.
    public List<Product> GetAll()
    {
        return GetProducts();
    }

    // Returns the product with this ID, or null if it does not exist.
    public Product? FindById(int id)
    {
        return GetProducts().FirstOrDefault(product => product.Id == id);
    }

    // Returns products whose category equals the given text, ignoring case.
    public List<Product> FindByCategory(string category)
    {
        return GetProducts()
            .Where(product => string.Equals(product.Category, category, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    // Returns products whose name contains the given text, ignoring case.
    public List<Product> FindByName(string name)
    {
        return GetProducts()
            .Where(product => product.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    // Returns products with a price in the given range.
    public List<Product> FindByPriceRange(decimal min, decimal max)
    {
        // Business rule: the lower bound cannot be bigger than the upper bound.
        if (min > max)
        {
            throw new ServiceException("Minimum price cannot be greater than maximum price.");
        }

        return GetProducts()
            .Where(product => product.Price >= min && product.Price <= max)
            .ToList();
    }

    // Returns all products in the chosen order: "id", "name" or "price".
    public List<Product> GetSorted(string sortBy)
    {
        var products = GetProducts();

        switch (sortBy.ToLower())
        {
            case "id":
                return products.OrderBy(p => p.Id).ToList();
            case "name":
                return products.OrderBy(p => p.Name).ToList();
            case "price":
                return products.OrderBy(p => p.Price).ToList();
            default:
                throw new ServiceException("Unknown sort option. Use id, name or price.");
        }
    }

    // Gets products from the DAO. If the DAO fails, throws a ServiceException instead.
    private List<Product> GetProducts()
    {
        try
        {
            return productDao.GetAll();
        }
        catch (DaoException ex)
        {
            // Add the DAL message, which includes the file path, and keep the original error.
            throw new ServiceException("Could not load products. " + ex.Message, ex);
        }
    }
    private static readonly string[] SupportedCategories = { "dishes", "Cookware", "Food", "Metals" };
    
    public bool IsCategorySupported(string category)
    {
        return SupportedCategories.Contains(category, StringComparer.OrdinalIgnoreCase);
    }
}