using WarehouseSearchSystem.Domain.Entities;

namespace WarehouseSearchSystem.DAL.DAO;

// Creates a ProductJsonDao for the given JSON file.
public class ProductJsonDaoFactory : IProductDaoFactory
{
    private readonly string filePath;

    public ProductJsonDaoFactory(string filePath)
    {
        this.filePath = filePath;
    }

    // Creates a new DAO that reads the JSON file.
    public IProductDao Create()
    {
        return new ProductJsonDao(filePath);
    }
}