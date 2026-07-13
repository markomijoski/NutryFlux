using Microsoft.AspNetCore.Mvc;
using NutryFlux.Web.Mappers;
using NutryFlux.Web.Request;

namespace NutryFlux.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IngredientController : ControllerBase
{
    private readonly IngredientMapper _ingredientMapper;

    public IngredientController(IngredientMapper ingredientMapper)
    {
        _ingredientMapper = ingredientMapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _ingredientMapper.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _ingredientMapper.GetByIdAsync(id);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] IngredientRequest request)
    {
        var result = await _ingredientMapper.InsertAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] IngredientRequest request)
    {
        var result = await _ingredientMapper.UpdateAsync(id, request);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _ingredientMapper.DeleteAsync(id);
        return Ok(result);
    }
    
    // [HttpGet("search-external")]
    // public async Task<IActionResult> SearchExternal([FromQuery] string query, [FromQuery] bool autoSelectFirst = false)
    // {
    //     if (autoSelectFirst)
    //     {
    //         var inserted = await _ingredientMapper.SearchAndInsertFirstAsync(query);
    //
    //         if (inserted == null)
    //         {
    //             return NotFound($"No OpenFoodFacts results found for '{query}'");
    //         }
    //
    //         return Ok(inserted);
    //     }
    //
    //     var result = await _ingredientMapper.SearchExternalAsync(query);
    //     return Ok(result);
    // }
}