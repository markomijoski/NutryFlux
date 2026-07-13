using Microsoft.AspNetCore.Mvc;
using NutryFlux.Web.Mappers;
using NutryFlux.Web.Request;

namespace NutryFlux.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MealPlanController : ControllerBase
{
    private readonly MealPlanMapper _mealPlanMapper;

    public MealPlanController(MealPlanMapper mealPlanMapper)
    {
        _mealPlanMapper = mealPlanMapper;
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetAllByUserId(Guid userId)
    {
        var result = await _mealPlanMapper.GetAllByUserIdAsync(userId);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mealPlanMapper.GetByIdAsync(id);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] MealPlanRequest request)
    {
        var result = await _mealPlanMapper.InsertAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] MealPlanRequest request)
    {
        var result = await _mealPlanMapper.UpdateAsync(id, request);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mealPlanMapper.DeleteAsync(id);
        return Ok(result);
    }

    [HttpGet("user/{userId:guid}/active")]
    public async Task<IActionResult> GetActive(Guid userId, [FromQuery] DateOnly date)
    {
        var result = await _mealPlanMapper.GetActiveByUserIdAsync(userId, date);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }
    
    [HttpPost("{id:guid}/allocate-inventory")]
    public async Task<IActionResult> AllocateInventory(Guid id)
    {
        var result = await _mealPlanMapper.AllocateInventoryAsync(id);
        return Ok(result);
    }
}