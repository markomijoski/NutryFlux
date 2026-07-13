using NutryFlux.Domain.Models;
using NutryFlux.Repository.Interface;
using NutryFlux.Service.Interface;

namespace NutryFlux.Service.Implementation;

public class IngredientService : IIngredientService
{
    private readonly IRepository<Ingredient> _repository;

    public IngredientService(IRepository<Ingredient> repository)
    {
        _repository = repository;
    }

    public async Task<List<Ingredient>> GetAllAsync()
    {
        var result = await _repository.GetAllAsync(x => x);
        return result.ToList();
    }

    public async Task<Ingredient?> GetByIdAsync(Guid id)
    {
        return await _repository.Get(selector: x => x, predicate: x => x.Id == id);
    }

    public async Task<Ingredient> GetByIdNotNullAsync(Guid id)
    {
        var result = await GetByIdAsync(id);

        if (result == null)
        {
            throw new InvalidOperationException($"Ingredient with id {id} not found");
        }

        return result;
    }

    public async Task<Ingredient> InsertAsync(string name, double caloriesPer100,
        double proteinPer100, double fatPer100, double carbsPer100, string? externalId)
    {
        var ingredientToInsert = new Ingredient
        {
            Name = name,
            CaloriesPer100 = caloriesPer100,
            ProteinPer100 = proteinPer100,
            FatPer100 = fatPer100,
            CarbsPer100 = carbsPer100,
            ExternalId = externalId
        };

        return await _repository.InsertAsync(ingredientToInsert);
    }

    public async Task<Ingredient> UpdateAsync(Guid id, string name, double caloriesPer100,
        double proteinPer100, double fatPer100, double carbsPer100)
    {
        var ingredientToUpdate = await GetByIdNotNullAsync(id);
        ingredientToUpdate.Name = name;
        ingredientToUpdate.CaloriesPer100 = caloriesPer100;
        ingredientToUpdate.ProteinPer100 = proteinPer100;
        ingredientToUpdate.FatPer100 = fatPer100;
        ingredientToUpdate.CarbsPer100 = carbsPer100;

        return await _repository.UpdateAsync(ingredientToUpdate);
    }

    public async Task<Ingredient> DeleteByIdAsync(Guid id)
    {
        var ingredientToDelete = await GetByIdNotNullAsync(id);
        return await _repository.DeleteAsync(ingredientToDelete);
    }

    public async Task<Ingredient?> GetByExternalIdAsync(string externalId)
    {
        return await _repository.Get(selector: x => x, predicate: x => x.ExternalId == externalId);
    }

    public async Task<List<Ingredient>> GetAllByNamesInAsync(List<string> names)
    {
        var result = await _repository.GetAllAsync(
            selector: x => x,
            predicate: x => names.Contains(x.Name));
        return result.ToList();
    }

    // Се повикува од ETL background job по секој успешен fetch од OpenFoodFacts
    public async Task<Ingredient> UpdateSyncedDataAsync(Guid id, double caloriesPer100,
        double proteinPer100, double fatPer100, double carbsPer100)
    {
        var ingredientToUpdate = await GetByIdNotNullAsync(id);
        ingredientToUpdate.CaloriesPer100 = caloriesPer100;
        ingredientToUpdate.ProteinPer100 = proteinPer100;
        ingredientToUpdate.FatPer100 = fatPer100;
        ingredientToUpdate.CarbsPer100 = carbsPer100;
        ingredientToUpdate.LastSyncedAt = DateTime.UtcNow;

        return await _repository.UpdateAsync(ingredientToUpdate);
    }
}