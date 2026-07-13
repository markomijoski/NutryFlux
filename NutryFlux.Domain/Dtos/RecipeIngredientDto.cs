using NutryFlux.Domain.Enums;

namespace NutryFlux.Domain.Dtos;

public record RecipeIngredientDto(
    Guid IngredientId,
    string IngredientName,
    double Quantity,
    UnitOfMeasure Unit);