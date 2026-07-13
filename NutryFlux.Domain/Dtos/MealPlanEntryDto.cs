using NutryFlux.Domain.Enums;

namespace NutryFlux.Domain.Dtos;

public record MealPlanEntryDto(
    Guid RecipeId,
    string RecipeName,
    DateOnly Date,
    MealType MealType,
    double Servings);