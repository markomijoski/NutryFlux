using Microsoft.AspNetCore.Mvc;
using NutryFlux.Web.Mappers;
using NutryFlux.Web.Request;

namespace NutryFlux.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecipeController : ControllerBase
{
    private readonly RecipeMapper _recipeMapper;

    public RecipeController(RecipeMapper recipeMapper)
    {
        _recipeMapper = recipeMapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _recipeMapper.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _recipeMapper.GetByIdAsync(id);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] RecipeRequest request)
    {
        var result = await _recipeMapper.InsertAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] RecipeRequest request)
    {
        var result = await _recipeMapper.UpdateAsync(id, request);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _recipeMapper.DeleteAsync(id);
        return Ok(result);
    }
}