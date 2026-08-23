using CRN.ProductApi.API.Filters;
using CRN.ProductApi.Application.DTOs;
using CRN.ProductApi.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CRN.ProductApi.API.Controllers;

/// <summary>CRUD endpoints for Item (stock quantity records tied to a Product).</summary>
[ApiController]
[Authorize]
[Route("api/v1/items")]
[ServiceFilter(typeof(ActionLoggingFilter))]
public class ItemsController : ControllerBase
{
    private readonly IItemService _itemService;
    private readonly IValidator<CreateItemDto> _createValidator;
    private readonly IValidator<UpdateItemDto> _updateValidator;

    public ItemsController(
        IItemService itemService,
        IValidator<CreateItemDto> createValidator,
        IValidator<UpdateItemDto> updateValidator)
    {
        _itemService = itemService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>GET /api/v1/items?page=1&amp;pageSize=10</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<ItemDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 100 ? 10 : pageSize;

        var result = await _itemService.GetAllAsync(page, pageSize);
        return Ok(result);
    }

    /// <summary>GET /api/v1/items/5</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ItemDto>> GetById(int id)
    {
        var item = await _itemService.GetByIdAsync(id);
        return Ok(item);
    }

    /// <summary>POST /api/v1/items</summary>
    [HttpPost]
    public async Task<ActionResult<ItemDto>> Create([FromBody] CreateItemDto dto)
    {
        var validation = await _createValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            return ValidationProblem(BuildModelState(validation));
        }

        var created = await _itemService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>PUT /api/v1/items/5</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ItemDto>> Update(int id, [FromBody] UpdateItemDto dto)
    {
        var validation = await _updateValidator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            return ValidationProblem(BuildModelState(validation));
        }

        var updated = await _itemService.UpdateAsync(id, dto);
        return Ok(updated);
    }

    /// <summary>DELETE /api/v1/items/5 - sensitive operation, requires the Admin role.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _itemService.DeleteAsync(id);
        return NoContent();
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
