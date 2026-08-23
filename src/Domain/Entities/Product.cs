namespace CRN.ProductApi.Domain.Entities;

/// <summary>
/// Represents a product. Matches the "Product" table in the assessment's database design.
/// </summary>
public class Product
{
    public int Id { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    // Navigation property: one product can have many stock items.
    public ICollection<Item> Items { get; set; } = new List<Item>();
}
