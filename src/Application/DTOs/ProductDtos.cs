namespace CRN.ProductApi.Application.DTOs;

/// <summary>What we return to the client when reading a product.</summary>
public class ProductDto
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public List<ItemDto> Items { get; set; } = new();
}

/// <summary>What the client sends us to create a product. Audit fields are set server-side.</summary>
public class CreateProductDto
{
    public string ProductName { get; set; } = string.Empty;
}

/// <summary>What the client sends us to update a product.</summary>
public class UpdateProductDto
{
    public string ProductName { get; set; } = string.Empty;
}
