using NutryFlux.Domain.Enums;
using NutryFlux.Domain.Models;

namespace NutryFlux.Service.Interface;

public interface IMealPlanEntryService
{
    Task<List<MealPlanEntry>> GetAllByMealPlanIdAsync(Guid mealPlanId);
    Task<MealPlanEntry?> GetByIdAsync(Guid id);

    Task<MealPlanEntry> InsertAsync(Guid mealPlanId, Guid recipeId,
        DateOnly date, MealType mealType, double servings);

    Task<MealPlanEntry> UpdateAsync(Guid id, DateOnly date, MealType mealType, double servings);
    Task<MealPlanEntry> DeleteByIdAsync(Guid id);
}