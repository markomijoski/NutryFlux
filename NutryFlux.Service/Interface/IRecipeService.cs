using NutryFlux.Domain.Models;

namespace NutryFlux.Service.Interface;

public interface IRecipeService
{
    Task<List<Recipe>> GetAllAsync();
    Task<Recipe?> GetByIdAsync(Guid id);
    Task<Recipe> GetByIdNotNullAsync(Guid id);

    Task<Recipe> InsertAsync(string name, string? description,
        int preparationTimeMinutes, string? instructions);

    Task<Recipe> UpdateAsync(Guid id, string name, string? description,
        int preparationTimeMinutes, string? instructions);

    Task<Recipe> DeleteByIdAsync(Guid id);

    Task<Recipe?> GetByNameAsync(string name);
    Task<List<Recipe>> GetAllContainingIngredientIdsAsync(List<Guid> ingredientIds);
    Task<double> CalculateTotalCaloriesAsync(Guid recipeId);
    
    Task<Recipe?> GetByIdWithDetailsAsync(Guid id);
    Task<Recipe> GetByIdWithDetailsNotNullAsync(Guid id);
    Task<List<Recipe>> GetAllWithDetailsAsync();
}