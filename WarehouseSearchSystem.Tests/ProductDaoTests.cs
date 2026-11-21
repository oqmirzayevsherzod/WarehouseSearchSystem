using System;
using System.IO;
using WarehouseSearchSystem.DAL;
using WarehouseSearchSystem.DAL.DAO;
using WarehouseSearchSystem.DAL.Sources;
using Xunit;

namespace WarehouseSearchSystem.Tests;

public class ProductDaoTests
{
    // A missing file must throw DaoException.
    [Fact]
    public void GetAll_MissingFile_ThrowsDaoException()
    {
        var dao = new ProductDao(new ProductCsvSource("does-not-exist.csv"));

        Assert.Throws<DaoException>(() => dao.GetAll());
    }

    // A file with only a header gives an empty list.
    [Fact]
    public void GetAll_HeaderOnly_ReturnsEmptyList()
    {
        // Create a temporary file for this test.
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "Id;Name;Category;Price;Quantity" + Environment.NewLine);
            var dao = new ProductDao(new ProductCsvSource(path));

            var products = dao.GetAll();

            Assert.Empty(products);
        }
        finally
        {
            // Delete the temporary file, even if the test fails.
            File.Delete(path);
        }
    }

    // A valid file: the header is skipped and empty lines are ignored.
    [Fact]
    public void GetAll_ValidFile_ReturnsAllProducts()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path,
                "Id;Name;Category;Price;Quantity" + Environment.NewLine +
                "1;Plate;Dishes;25.5;10" + Environment.NewLine +
                Environment.NewLine +
                "2;Bowl;Dishes;12;5" + Environment.NewLine);
            var dao = new ProductDao(new ProductCsvSource(path));

            var products = dao.GetAll();

            Assert.Equal(2, products.Count);
            Assert.Equal("Bowl", products[1].Name);
        }
        finally
        {
            File.Delete(path);
        }
    }

    // A bad line in the file must throw DaoException.
    [Fact]
    public void GetAll_BadLine_ThrowsDaoException()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path,
                "Id;Name;Category;Price;Quantity" + Environment.NewLine +
                "x;Plate;Dishes;25.5;10" + Environment.NewLine);
            var dao = new ProductDao(new ProductCsvSource(path));

            Assert.Throws<DaoException>(() => dao.GetAll());
        }
        finally
        {
            File.Delete(path);
        }
    }
}