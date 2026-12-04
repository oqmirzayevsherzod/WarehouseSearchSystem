using WarehouseSearchSystem.Domain.Entities;

namespace WarehouseSearchSystem.Service.Services;

// Service interface for product operations.
public interface IProductService
{
    // Returns all products in the warehouse.
    List<Product> GetAll();

    // Returns the product with this ID, or null if it does not exist.
    Product? FindById(int id);
    
    // Returns all products in the given category. Case does not matter.
    List<Product> FindByCategory(string category);
    
    // Returns products whose price is between min and max (both included).
    List<Product> FindByPriceRange(decimal min, decimal max);
    
    // Returns products whose name contains the text, ignoring case.
    List<Product> FindByName(string name);
    
    // Returns all products sorted by "id", "name" or "price".
    List<Product> GetSorted(string sortBy);
    
    bool IsCategorySupported(string category);
}