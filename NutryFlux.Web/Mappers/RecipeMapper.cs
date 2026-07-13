using NutryFlux.Service.Interface;
using NutryFlux.Web.Extensions;
using NutryFlux.Web.Request;
using NutryFlux.Web.Response;

namespace NutryFlux.Web.Mappers;

public class RecipeMapper
{
    private readonly IRecipeService _recipeService;
    private readonly IRecipeIngredientService _recipeIngredientService;

    public RecipeMapper(IRecipeService recipeService, IRecipeIngredientService recipeIngredientService)
    {
        _recipeService = recipeService;
        _recipeIngredientService = recipeIngredientService;
    }

    public async Task<List<RecipeResponse>> GetAllAsync()
    {
        var result = await _recipeService.GetAllWithDetailsAsync();
        return result.ToResponse();
    }

    public async Task<RecipeResponse?> GetByIdAsync(Guid id)
    {
        var result = await _recipeService.GetByIdWithDetailsAsync(id);
        return result?.ToResponse();
    }

    public async Task<RecipeResponse> InsertAsync(RecipeRequest request)
    {
        var recipe = await _recipeService.InsertAsync(
            request.Name, request.Description, request.PreparationTimeMinutes, request.Instructions);

        foreach (var ingredientRequest in request.Ingredients)
        {
            await _recipeIngredientService.InsertAsync(
                recipe.Id, ingredientRequest.IngredientId, ingredientRequest.Quantity, ingredientRequest.Unit);
        }

        var result = await _recipeService.GetByIdWithDetailsNotNullAsync(recipe.Id);
        return result.ToResponse();
    }

    public async Task<RecipeResponse> UpdateAsync(Guid id, RecipeRequest request)
    {
        await _recipeService.UpdateAsync(id, request.Name, request.Description,
            request.PreparationTimeMinutes, request.Instructions);

        var existingIngredients = await _recipeIngredientService.GetAllByRecipeIdAsync(id);

        foreach (var existing in existingIngredients)
        {
            await _recipeIngredientService.DeleteByIdAsync(existing.Id);
        }

        foreach (var ingredientRequest in request.Ingredients)
        {
            await _recipeIngredientService.InsertAsync(
                id, ingredientRequest.IngredientId, ingredientRequest.Quantity, ingredientRequest.Unit);
        }

        var result = await _recipeService.GetByIdWithDetailsNotNullAsync(id);
        return result.ToResponse();
    }

    public async Task<RecipeResponse> DeleteAsync(Guid id)
    {
        var result = await _recipeService.DeleteByIdAsync(id);
        return result.ToResponse();
    }
}