namespace WarehouseSearchSystem.Domain.Entities;

// A product in the warehouse.
public class Product
{
    // Values can be set only when the object is created.
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Category { get; init; } = string.Empty;

    public decimal Price { get; init; }

    public int Quantity { get; init; }
}