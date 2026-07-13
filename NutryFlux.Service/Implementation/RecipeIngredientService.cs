using NutryFlux.Domain.Enums;
using NutryFlux.Domain.Models;
using NutryFlux.Repository.Interface;
using NutryFlux.Service.Interface;

namespace NutryFlux.Service.Implementation;

public class RecipeIngredientService : IRecipeIngredientService
{
    private readonly IRepository<RecipeIngredient> _repository;

    public RecipeIngredientService(IRepository<RecipeIngredient> repository)
    {
        _repository = repository;
    }

    public async Task<List<RecipeIngredient>> GetAllByRecipeIdAsync(Guid recipeId)
    {
        var result = await _repository.GetAllAsync(
            selector: x => x,
            predicate: x => x.RecipeId == recipeId);
        return result.ToList();
    }

    public async Task<RecipeIngredient?> GetByIdAsync(Guid id)
    {
        return await _repository.Get(selector: x => x, predicate: x => x.Id == id);
    }

    public async Task<RecipeIngredient> GetByIdNotNullAsync(Guid id)
    {
        var result = await GetByIdAsync(id);

        if (result == null)
        {
            throw new InvalidOperationException($"RecipeIngredient with id {id} not found");
        }

        return result;
    }

    public async Task<RecipeIngredient> InsertAsync(Guid recipeId, Guid ingredientId, double quantity, UnitOfMeasure unit)
    {
        var entityToInsert = new RecipeIngredient
        {
            RecipeId = recipeId,
            IngredientId = ingredientId,
            Quantity = quantity,
            Unit = unit
        };

        return await _repository.InsertAsync(entityToInsert);
    }

    public async Task<RecipeIngredient> UpdateAsync(Guid id, double quantity, UnitOfMeasure unit)
    {
        var entityToUpdate = await GetByIdNotNullAsync(id);
        entityToUpdate.Quantity = quantity;
        entityToUpdate.Unit = unit;

        return await _repository.UpdateAsync(entityToUpdate);
    }

    public async Task<RecipeIngredient> DeleteByIdAsync(Guid id)
    {
        var entityToDelete = await GetByIdNotNullAsync(id);
        return await _repository.DeleteAsync(entityToDelete);
    }
}