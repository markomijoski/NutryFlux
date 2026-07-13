using NutryFlux.Domain.Enums;

namespace NutryFlux.Web.Response;

public record MealPlanEntryResponse(
    Guid Id,
    Guid RecipeId,
    string RecipeName,
    DateOnly Date,
    MealType MealType,
    double Servings,
    double Calories
);

public record MealPlanResponse(
    Guid Id,
    Guid UserId,
    DateOnly StartDate,
    DateOnly EndDate,
    List<MealPlanEntryResponse> Entries,
    double TotalCalories,
    double? TargetDailyCalories,
    double? AverageDailyCalories
);