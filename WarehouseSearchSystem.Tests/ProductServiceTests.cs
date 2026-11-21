using System.Collections.Generic;
using WarehouseSearchSystem.Domain.Entities;
using WarehouseSearchSystem.Service;
using WarehouseSearchSystem.Service.Services;
using WarehouseSearchSystem.Tests.Fakes;
using Xunit;

namespace WarehouseSearchSystem.Tests;

public class ProductServiceTests
{
    // Test data. Every test uses the same three products.
    private static readonly List<Product> TestProducts = new List<Product>
    {
        new Product { Id = 1, Name = "Plate", Category = "Dishes", Price = 25.5m, Quantity = 10 },
        new Product { Id = 2, Name = "Bowl", Category = "Dishes", Price = 12m, Quantity = 5 },
        new Product { Id = 3, Name = "Pan", Category = "Cookware", Price = 45m, Quantity = 3 }
    };

    // Creates a service that uses the fake data, not a real file.
    private static ProductService CreateService()
    {
        var dao = new InMemoryProductDao(TestProducts);
        var factory = new InMemoryProductDaoFactory(dao);
        return new ProductService(factory);
    }

    [Fact]
    public void GetAll_ReturnsAllProducts()
    {
        // Arrange
        var service = CreateService();

        // Act
        var products = service.GetAll();

        // Assert
        Assert.Equal(3, products.Count);
    }

    [Fact]
    public void FindById_ExistingId_ReturnsProduct()
    {
        // Arrange
        var service = CreateService();

        // Act
        var product = service.FindById(2);

        // Assert
        Assert.NotNull(product);
        Assert.Equal("Bowl", product!.Name);
    }

    [Fact]
    public void FindById_MissingId_ReturnsNull()
    {
        // Arrange
        var service = CreateService();

        // Act
        var product = service.FindById(99);

        // Assert
        Assert.Null(product);
    }

    [Theory]
    [InlineData("dishes")]
    [InlineData("DISHES")]
    public void FindByCategory_IgnoresCase_ReturnsMatches(string category)
    {
        // Arrange
        var service = CreateService();

        // Act
        var products = service.FindByCategory(category);

        // Assert
        Assert.Equal(2, products.Count);
    }

    [Fact]
    public void FindByPriceRange_IncludesBorders()
    {
        // Arrange
        var service = CreateService();

        // Act
        var products = service.FindByPriceRange(12m, 25.5m);

        // Assert: Bowl (12) and Plate (25.5) are both included.
        Assert.Equal(2, products.Count);
    }

    [Fact]
    public void FindByPriceRange_MinGreaterThanMax_ThrowsServiceException()
    {
        // Arrange
        var service = CreateService();

        // Act & Assert
        Assert.Throws<ServiceException>(() => service.FindByPriceRange(50m, 10m));
    }
}