using NutryFlux.Domain.Enums;

namespace NutryFlux.Web.Response;

public record RecipeIngredientResponse(
    Guid IngredientId,
    string IngredientName,
    double Quantity,
    UnitOfMeasure Unit
);

public record RecipeResponse(
    Guid Id,
    string Name,
    string? Description,
    int PreparationTimeMinutes,
    string? Instructions,
    List<RecipeIngredientResponse> Ingredients,
    double TotalCalories
);