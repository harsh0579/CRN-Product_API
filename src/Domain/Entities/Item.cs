namespace CRN.ProductApi.Domain.Entities;

/// <summary>
/// Represents a stock item linked to a product. Matches the "Item" table in the assessment's database design.
/// </summary>
public class Item
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    // Navigation property back to the parent product.
    public Product? Product { get; set; }
}
