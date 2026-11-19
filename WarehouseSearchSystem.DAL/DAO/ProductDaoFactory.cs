using WarehouseSearchSystem.DAL.Sources;
using WarehouseSearchSystem.Domain.Entities;

namespace WarehouseSearchSystem.DAL.DAO;

// Creates ProductDao objects.
public class ProductDaoFactory : IProductDaoFactory
{
    private readonly ISource<Product> source;

    // The source is given to the factory once, then reused.
    public ProductDaoFactory(ISource<Product> source)
    {
        this.source = source;
    }

    // Creates a new ProductDao.
    public IProductDao Create()
    {
        return new ProductDao(source);
    }
}