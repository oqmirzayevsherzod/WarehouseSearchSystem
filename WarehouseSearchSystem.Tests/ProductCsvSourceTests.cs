using WarehouseSearchSystem.DAL;
using WarehouseSearchSystem.DAL.Sources;
using Xunit;

namespace WarehouseSearchSystem.Tests;

public class ProductCsvSourceTests
{
    // Test a line that is correct.
    [Fact]
    public void Parse_ValidLine_ReturnsProduct()
    {
        // Arrange
        var source = new ProductCsvSource("unused.csv");

        // Act
        var product = source.Parse("1;Plate;Dishes;25.5;10");

        // Assert
        Assert.Equal(1, product.Id);
        Assert.Equal("Plate", product.Name);
        Assert.Equal("Dishes", product.Category);
        Assert.Equal(25.5m, product.Price);
        Assert.Equal(10, product.Quantity);
    }

    // A line with a wrong price must throw DaoException.
    [Fact]
    public void Parse_InvalidPrice_ThrowsDaoException()
    {
        // Arrange
        var source = new ProductCsvSource("unused.csv");

        // Act & Assert
        Assert.Throws<DaoException>(() => source.Parse("1;Plate;Dishes;abc;10"));
    }

    // A line with too few columns must throw DaoException.
    [Fact]
    public void Parse_WrongColumnCount_ThrowsDaoException()
    {
        // Arrange
        var source = new ProductCsvSource("unused.csv");

        // Act & Assert
        Assert.Throws<DaoException>(() => source.Parse("1;Plate;Dishes"));
    }
}