using System.ComponentModel.DataAnnotations;
using NutryFlux.Domain.Enums;

namespace NutryFlux.Web.Request;

public record MealPlanEntryRequest(
    [Required] Guid RecipeId,
    [Required] DateOnly Date,
    [Required] MealType MealType,
    [Required][Range(0.01, double.MaxValue)] double Servings
);

public record MealPlanRequest(
    [Required] Guid UserId,
    [Required] DateOnly StartDate,
    [Required] DateOnly EndDate,
    [Required] List<MealPlanEntryRequest> Entries
);