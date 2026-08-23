using CRN.ProductApi.API.Filters;
using CRN.ProductApi.Application.DTOs;
using CRN.ProductApi.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CRN.ProductApi.API.Controllers;

/// <summary>
/// CRUD endpoints for Product, plus a convenience endpoint to list a product's items.
/// Route is version-prefixed ("v1") - simple URL-segment API versioning, which is
/// explicit and easy to reason about without pulling in an extra versioning package.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/products")]
[ServiceFilter(typeof(ActionLoggingFilter))]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IValidator<CreateProductDto> _createValidator;
    private readonly IValidator<UpdateProductDto> _updateValidator;

    public ProductsController(
        IProductService productService,
        IValidator<CreateProductDto> createValidator,
        IValidator<UpdateProductDto> updateValidator)
    {
        _productService = productService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>GET /api/v1/products?page=1&amp;pageSize=10</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 100 ? 10 : pageSize;

        var result = await _productService.GetAllAsync(page, pageSize);
        return Ok(result);
    }

    /// <summary>GET /api/v1/products/5</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        return Ok(product);
    }

    /// <summary>GET /api/v1/products/5/items - the "related resources" endpoint.</summary>
    [HttpGet("{id:int}/items")]
    public async Task<ActionResult<List<ItemDto>>> GetItems(int id)
    {
        var items = await _productService.GetItemsForProductAsync(id);
        return Ok(items);
    }

    /// <summary>POST /api/v1/products</summary>
    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductDto dto)
    {
        var validation = await _createValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            return ValidationProblem(BuildModelState(validation));
        }

        var performedBy = CurrentUsername();
        var created = await _productService.CreateAsync(dto, performedBy);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>PUT /api/v1/products/5</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductDto>> Update(int id, [FromBody] UpdateProductDto dto)
    {
        var validation = await _updateValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            return ValidationProblem(BuildModelState(validation));
        }

        var performedBy = CurrentUsername();
        var updated = await _productService.UpdateAsync(id, dto, performedBy);

        return Ok(updated);
    }

    /// <summary>DELETE /api/v1/products/5 - sensitive operation, requires the Admin role.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _productService.DeleteAsync(id);
        return NoContent();
    }

    private string CurrentUsername()
    {
        return User.FindFirst("sub")?.Value
            ?? User.FindFirst("unique_name")?.Value
            ?? "unknown";
    }

    private static ModelStateDictionary BuildModelState(FluentValidation.Results.ValidationResult validation)
    {
        var modelState = new ModelStateDictionary();
        foreach (var error in validation.Errors)
        {
            modelState.AddModelError(error.PropertyName, error.ErrorMessage);
        }
        return modelState;
    }
}
