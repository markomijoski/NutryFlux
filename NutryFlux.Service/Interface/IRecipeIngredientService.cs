using NutryFlux.Domain.Enums;
using NutryFlux.Domain.Models;

namespace NutryFlux.Service.Interface;

public interface IRecipeIngredientService
{
    Task<List<RecipeIngredient>> GetAllByRecipeIdAsync(Guid recipeId);
    Task<RecipeIngredient?> GetByIdAsync(Guid id);
    Task<RecipeIngredient> InsertAsync(Guid recipeId, Guid ingredientId, double quantity, UnitOfMeasure unit);
    Task<RecipeIngredient> UpdateAsync(Guid id, double quantity, UnitOfMeasure unit);
    Task<RecipeIngredient> DeleteByIdAsync(Guid id);
}