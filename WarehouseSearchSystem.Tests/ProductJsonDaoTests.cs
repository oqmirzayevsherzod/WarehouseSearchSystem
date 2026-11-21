using System;
using System.IO;
using WarehouseSearchSystem.DAL;
using WarehouseSearchSystem.DAL.DAO;
using Xunit;

namespace WarehouseSearchSystem.Tests;

public class ProductJsonDaoTests
{
    // A valid JSON file gives the products.
    [Fact]
    public void GetAll_ValidJson_ReturnsProducts()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path,
                "[{\"Id\":1,\"Name\":\"Plate\",\"Category\":\"Dishes\",\"Price\":25.5,\"Quantity\":10}]");
            var dao = new ProductJsonDao(path);

            var products = dao.GetAll();

            Assert.Single(products);
            Assert.Equal("Plate", products[0].Name);
            Assert.Equal(25.5m, products[0].Price);
        }
        finally
        {
            File.Delete(path);
        }
    }

    // A missing file must throw DaoException.
    [Fact]
    public void GetAll_MissingFile_ThrowsDaoException()
    {
        var dao = new ProductJsonDao("does-not-exist.json");

        Assert.Throws<DaoException>(() => dao.GetAll());
    }

    // Broken JSON must throw DaoException.
    [Fact]
    public void GetAll_InvalidJson_ThrowsDaoException()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "[{ broken");
            var dao = new ProductJsonDao(path);

            Assert.Throws<DaoException>(() => dao.GetAll());
        }
        finally
        {
            File.Delete(path);
        }
    }
}