using WarehouseSearchSystem.Domain.Entities;

namespace WarehouseSearchSystem.Service.Services;

// Service interface for product operations.
public interface IProductService
{
    // Returns all products in the warehouse.
    List<Product> GetAll();

    // Returns the product with this ID, or null if it does not exist.
    Product? FindById(int id);
}