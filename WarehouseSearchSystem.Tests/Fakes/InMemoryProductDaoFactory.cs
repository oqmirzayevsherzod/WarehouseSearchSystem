using WarehouseSearchSystem.DAL.DAO;

namespace WarehouseSearchSystem.Tests.Fakes;

// A fake factory. It always gives back the same fake DAO.
public class InMemoryProductDaoFactory : IProductDaoFactory
{
    private readonly IProductDao productDao;

    public InMemoryProductDaoFactory(IProductDao productDao)
    {
        this.productDao = productDao;
    }

    // Returns the fake DAO that was given in the constructor.
    public IProductDao Create()
    {
        return productDao;
    }
}