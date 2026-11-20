using System.Linq;
using WarehouseSearchSystem.DAL.DAO;
using WarehouseSearchSystem.Domain.Entities;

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

    // Returns all products by asking the DAO.
    public List<Product> GetAll()
    {
        return productDao.GetAll();
    }

    // Looks through all products and returns the first one with this ID.
    // FirstOrDefault returns null if nothing matches.
    public Product? FindById(int id)
    {
        return productDao.GetAll().FirstOrDefault(product => product.Id == id);
    }
    
    // Returns products whose category equals the given text, ignoring case.
    public List<Product> FindByCategory(string category)
    {
        return productDao.GetAll()
            .Where(product => string.Equals(product.Category, category, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
    
    // Returns products with a price in the given range.
    public List<Product> FindByPriceRange(decimal min, decimal max)
    {
        // Business rule: the lower bound cannot be bigger than the upper bound.
        if (min > max)
        {
            throw new ArgumentException("Minimum price cannot be greater than maximum price.");
        }

        return productDao.GetAll()
            .Where(product => product.Price >= min && product.Price <= max)
            .ToList();
    }
}