using Microsoft.EntityFrameworkCore;
using NutryFlux.Domain.Models;
using NutryFlux.Repository.Interface;
using NutryFlux.Service.Interface;

namespace NutryFlux.Service.Implementation;

public class RecipeService : IRecipeService
{
    private readonly IRepository<Recipe> _repository;

    public RecipeService(IRepository<Recipe> repository)
    {
        _repository = repository;
    }

    public async Task<List<Recipe>> GetAllAsync()
    {
        var result = await _repository.GetAllAsync(x => x);
        return result.ToList();
    }

    public async Task<Recipe?> GetByIdAsync(Guid id)
    {
        return await _repository.Get(selector: x => x, predicate: x => x.Id == id);
    }

    public async Task<Recipe> GetByIdNotNullAsync(Guid id)
    {
        var result = await GetByIdAsync(id);

        if (result == null)
        {
            throw new InvalidOperationException($"Recipe with id {id} not found");
        }

        return result;
    }

    public async Task<Recipe> InsertAsync(string name, string? description,
        int preparationTimeMinutes, string? instructions)
    {
        var recipeToInsert = new Recipe
        {
            Name = name,
            Description = description,
            PreparationTimeMinutes = preparationTimeMinutes,
            Instructions = instructions
        };

        return await _repository.InsertAsync(recipeToInsert);
    }

    public async Task<Recipe> UpdateAsync(Guid id, string name, string? description,
        int preparationTimeMinutes, string? instructions)
    {
        var recipeToUpdate = await GetByIdNotNullAsync(id);
        recipeToUpdate.Name = name;
        recipeToUpdate.Description = description;
        recipeToUpdate.PreparationTimeMinutes = preparationTimeMinutes;
        recipeToUpdate.Instructions = instructions;

        return await _repository.UpdateAsync(recipeToUpdate);
    }

    public async Task<Recipe> DeleteByIdAsync(Guid id)
    {
        var recipeToDelete = await GetByIdNotNullAsync(id);
        return await _repository.DeleteAsync(recipeToDelete);
    }

    public async Task<Recipe?> GetByNameAsync(string name)
    {
        return await _repository.Get(selector: x => x, predicate: x => x.Name == name);
    }

    public async Task<List<Recipe>> GetAllContainingIngredientIdsAsync(List<Guid> ingredientIds)
    {
        var result = await _repository.GetAllAsync(
            selector: x => x,
            predicate: x => x.RecipeIngredients.Any(ri => ingredientIds.Contains(ri.IngredientId)));
        return result.ToList();
    }

    // Ова е основа за Inventory-Aware Planning рангирањето
    public async Task<double> CalculateTotalCaloriesAsync(Guid recipeId)
    {
        var recipe = await GetByIdNotNullAsync(recipeId);

        return recipe.RecipeIngredients.Sum(ri =>
            (ri.Ingredient.CaloriesPer100 / 100) * ri.Quantity);
    }
    
    public async Task<Recipe?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _repository.Get(
            selector: x => x,
            predicate: x => x.Id == id,
            include: x => x.Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient));
    }

    public async Task<Recipe> GetByIdWithDetailsNotNullAsync(Guid id)
    {
        var result = await GetByIdWithDetailsAsync(id);

        if (result == null)
        {
            throw new InvalidOperationException($"Recipe with id {id} not found");
        }

        return result;
    }

    public async Task<List<Recipe>> GetAllWithDetailsAsync()
    {
        var result = await _repository.GetAllAsync(
            selector: x => x,
            include: x => x.Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient));

        return result.ToList();
    }
}