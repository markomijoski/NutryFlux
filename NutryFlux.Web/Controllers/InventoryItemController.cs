using Microsoft.AspNetCore.Mvc;
using NutryFlux.Web.Mappers;
using NutryFlux.Web.Request;

namespace NutryFlux.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryItemController : ControllerBase
{
    private readonly InventoryItemMapper _inventoryItemMapper;

    public InventoryItemController(InventoryItemMapper inventoryItemMapper)
    {
        _inventoryItemMapper = inventoryItemMapper;
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetAllByUserId(Guid userId)
    {
        var result = await _inventoryItemMapper.GetAllByUserIdAsync(userId);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _inventoryItemMapper.GetByIdAsync(id);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] InventoryItemRequest request)
    {
        var result = await _inventoryItemMapper.InsertAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] InventoryItemUpdateRequest request)
    {
        var result = await _inventoryItemMapper.UpdateAsync(id, request);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _inventoryItemMapper.DeleteAsync(id);
        return Ok(result);
    }

    [HttpGet("user/{userId:guid}/expiring-soon")]
    public async Task<IActionResult> GetExpiringSoon(Guid userId, [FromQuery] int withinDays = 7)
    {
        var result = await _inventoryItemMapper.GetExpiringSoonAsync(userId, withinDays);
        return Ok(result);
    }

    [HttpGet("user/{userId:guid}/ingredient/{ingredientId:guid}/fefo-batches")]
    public async Task<IActionResult> GetFefoBatches(Guid userId, Guid ingredientId)
    {
        var result = await _inventoryItemMapper.GetFefoBatchesAsync(userId, ingredientId);
        return Ok(result);
    }
}