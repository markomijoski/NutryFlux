using NutryFlux.Domain.Enums;
using NutryFlux.Domain.Models;
using NutryFlux.Repository.Interface;
using NutryFlux.Service.Interface;

namespace NutryFlux.Service.Implementation;

public class MealPlanEntryService : IMealPlanEntryService
{
    private readonly IRepository<MealPlanEntry> _repository;

    public MealPlanEntryService(IRepository<MealPlanEntry> repository)
    {
        _repository = repository;
    }

    public async Task<List<MealPlanEntry>> GetAllByMealPlanIdAsync(Guid mealPlanId)
    {
        var result = await _repository.GetAllAsync(
            selector: x => x,
            predicate: x => x.MealPlanId == mealPlanId);
        return result.ToList();
    }

    public async Task<MealPlanEntry?> GetByIdAsync(Guid id)
    {
        return await _repository.Get(selector: x => x, predicate: x => x.Id == id);
    }

    public async Task<MealPlanEntry> GetByIdNotNullAsync(Guid id)
    {
        var result = await GetByIdAsync(id);

        if (result == null)
        {
            throw new InvalidOperationException($"MealPlanEntry with id {id} not found");
        }

        return result;
    }

    public async Task<MealPlanEntry> InsertAsync(Guid mealPlanId, Guid recipeId,
        DateOnly date, MealType mealType, double servings)
    {
        var entryToInsert = new MealPlanEntry
        {
            MealPlanId = mealPlanId,
            RecipeId = recipeId,
            Date = date,
            MealType = mealType,
            Servings = servings
        };

        return await _repository.InsertAsync(entryToInsert);
    }

    public async Task<MealPlanEntry> UpdateAsync(Guid id, DateOnly date, MealType mealType, double servings)
    {
        var entryToUpdate = await GetByIdNotNullAsync(id);
        entryToUpdate.Date = date;
        entryToUpdate.MealType = mealType;
        entryToUpdate.Servings = servings;

        return await _repository.UpdateAsync(entryToUpdate);
    }

    public async Task<MealPlanEntry> DeleteByIdAsync(Guid id)
    {
        var entryToDelete = await GetByIdNotNullAsync(id);
        return await _repository.DeleteAsync(entryToDelete);
    }
}