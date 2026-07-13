using NutryFlux.Domain.Models;

namespace NutryFlux.Service.Interface;

public interface IIngredientService
{
    Task<List<Ingredient>> GetAllAsync();
    Task<Ingredient?> GetByIdAsync(Guid id);
    Task<Ingredient> GetByIdNotNullAsync(Guid id);

    Task<Ingredient> InsertAsync(string name, double caloriesPer100,
        double proteinPer100, double fatPer100, double carbsPer100, string? externalId);

    Task<Ingredient> UpdateAsync(Guid id, string name, double caloriesPer100,
        double proteinPer100, double fatPer100, double carbsPer100);

    Task<Ingredient> DeleteByIdAsync(Guid id);

    Task<Ingredient?> GetByExternalIdAsync(string externalId);
    Task<List<Ingredient>> GetAllByNamesInAsync(List<string> names);
    Task<Ingredient> UpdateSyncedDataAsync(Guid id, double caloriesPer100,
        double proteinPer100, double fatPer100, double carbsPer100);
}