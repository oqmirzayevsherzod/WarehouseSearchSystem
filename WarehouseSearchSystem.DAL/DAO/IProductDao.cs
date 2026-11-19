using WarehouseSearchSystem.Domain.Entities;

namespace WarehouseSearchSystem.DAL.DAO;

public interface IProductDao
{
    List<Product> GetAll();
}