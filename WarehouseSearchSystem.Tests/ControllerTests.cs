using System.Collections.Generic;
using WarehouseSearchSystem.Domain.Entities;
using WarehouseSearchSystem.Service.Services;
using WarehouseSearchSystem.Tests.Fakes;
using Xunit;

// Short name for the Controller class, to avoid the clash with the namespace.
using AppController = WarehouseSearchSystem.Controller.Controller;

namespace WarehouseSearchSystem.Tests;

public class ControllerTests
{
    // Test data, the same as in the service tests.
    private static readonly List<Product> TestProducts = new List<Product>
    {
        new Product { Id = 1, Name = "Plate", Category = "Dishes", Price = 25.5m, Quantity = 10 },
        new Product { Id = 2, Name = "Bowl", Category = "Dishes", Price = 12m, Quantity = 5 },
        new Product { Id = 3, Name = "Pan", Category = "Cookware", Price = 45m, Quantity = 3 }
    };

    // Creates a controller that uses the fake data, not a real file.
    private static AppController CreateController()
    {
        var dao = new InMemoryProductDao(TestProducts);
        var factory = new InMemoryProductDaoFactory(dao);
        var service = new ProductService(factory);
        return new AppController(service);
    }

    [Fact]
    public void GetRequest_EmptyInput_ReturnsEmptyCommand()
    {
        // Arrange
        var controller = CreateController();

        // Act
        var request = controller.GetRequest("   ");

        // Assert
        Assert.Equal(string.Empty, request.Command);
        Assert.Empty(request.Parameters);
    }

    [Fact]
    public void GetRequest_CommandWithParameters_SplitsCorrectly()
    {
        // Arrange
        var controller = CreateController();

        // Act
        var request = controller.GetRequest("  find category plate  ");

        // Assert
        Assert.Equal("find", request.Command);
        Assert.Equal(new[] { "category", "plate" }, request.Parameters);
    }

    [Fact]
    public void Execute_FindCategory_ReturnsMatchingProducts()
    {
        // Arrange
        var controller = CreateController();
        var request = controller.GetRequest("find category dishes");

        // Act
        string result = controller.Execute(request);

        // Assert
        Assert.Contains("Plate", result);
        Assert.Contains("Bowl", result);
        Assert.DoesNotContain("Pan", result);
    }

    [Fact]
    public void Execute_FindCategoryNoMatch_ReturnsNoProductsMessage()
    {
        // Arrange
        var controller = CreateController();
        var request = controller.GetRequest("find category toys");

        // Act
        string result = controller.Execute(request);

        // Assert
        Assert.Equal("Category not supported.", result);
    }

    [Fact]
    public void Execute_Exit_ReturnsExit()
    {
        // Arrange
        var controller = CreateController();
        var request = controller.GetRequest("exit");

        // Act
        string result = controller.Execute(request);

        // Assert
        Assert.Equal("exit", result);
    }

    [Fact]
    public void Execute_UnknownCommand_ReturnsError()
    {
        // Arrange
        var controller = CreateController();
        var request = controller.GetRequest("delete all");

        // Act
        string result = controller.Execute(request);

        // Assert
        Assert.Equal("Error: unknown command \"delete\". Type help to see the commands.", result);
    }
    
    [Fact]
    public void Execute_FindById_ReturnsOneProduct()
    {
        // Arrange
        var controller = CreateController();
        var request = controller.GetRequest("find id 2");

        // Act
        string result = controller.Execute(request);

        // Assert
        Assert.Contains("Bowl", result);
        Assert.Contains("Dishes", result);
    }

    [Fact]
    public void Execute_FindPriceRange_ReturnsMatchingProducts()
    {
        // Arrange
        var controller = CreateController();
        var request = controller.GetRequest("find price 10 30");

        // Act
        string result = controller.Execute(request);

        // Assert
        Assert.Contains("Bowl", result);
        Assert.Contains("Plate", result);
        Assert.DoesNotContain("Pan", result);
    }
    
    [Fact]
    public void Execute_FindByName_IgnoresCase()
    {
        // Arrange
        var controller = CreateController();
        var request = controller.GetRequest("find name BOW");

        // Act
        string result = controller.Execute(request);

        // Assert
        Assert.Contains("Bowl", result);
        Assert.Contains("Dishes", result);
    }
    
    [Fact]
    public void Execute_Help_ReturnsCommandList()
    {
        // Arrange
        var controller = CreateController();
        var request = controller.GetRequest("help");

        // Act
        string result = controller.Execute(request);

        // Assert
        Assert.Contains("find category <name>", result);
        Assert.Contains("exit", result);
    }
}