using NutryFlux.Domain.Models;
using NutryFlux.Web.Response;

namespace NutryFlux.Web.Extensions;

public static class MealPlanExtensions
{
    public static MealPlanEntryResponse ToResponse(this MealPlanEntry entry, double totalRecipeCalories)
    {
        return new MealPlanEntryResponse(
            entry.Id,
            entry.RecipeId,
            entry.Recipe.Name,
            entry.Date,
            entry.MealType,
            entry.Servings,
            totalRecipeCalories * entry.Servings
        );
    }

    public static MealPlanResponse ToResponse(this MealPlan mealPlan,
        List<MealPlanEntryResponse> entries, double? targetDailyCalories)
    {
        var totalCalories = entries.Sum(e => e.Calories);
        var totalDays = mealPlan.EndDate.DayNumber - mealPlan.StartDate.DayNumber + 1;
        var averageDailyCalories = totalDays > 0 ? totalCalories / totalDays : 0;

        return new MealPlanResponse(
            mealPlan.Id,
            mealPlan.UserId,
            mealPlan.StartDate,
            mealPlan.EndDate,
            entries,
            totalCalories,
            targetDailyCalories,
            averageDailyCalories
        );
    }

    // public static List<MealPlanResponse> ToResponse(this List<MealPlan> mealPlans)
    // {
    //     return mealPlans.Select(x => x.ToResponse()).ToList();
    // }
    
    public static MealPlanEntryAllocationResponse ToResponse(this MealPlanEntryAllocation allocation)
    {
        return new MealPlanEntryAllocationResponse(
            allocation.Id,
            allocation.MealPlanEntryId,
            allocation.IngredientId,
            allocation.Ingredient.Name,
            allocation.InventoryItemId,
            allocation.QuantityAllocated
        );
    }
}