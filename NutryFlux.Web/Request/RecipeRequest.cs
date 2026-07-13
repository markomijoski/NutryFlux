using System.ComponentModel.DataAnnotations;
using NutryFlux.Domain.Enums;

namespace NutryFlux.Web.Request;

public record RecipeIngredientRequest(
    [Required] Guid IngredientId,
    [Required][Range(0.01, double.MaxValue)] double Quantity,
    [Required] UnitOfMeasure Unit
);

public record RecipeRequest(
    [Required] string Name,
    string? Description,
    [Required][Range(1, int.MaxValue)] int PreparationTimeMinutes,
    string? Instructions,
    [Required] List<RecipeIngredientRequest> Ingredients
);