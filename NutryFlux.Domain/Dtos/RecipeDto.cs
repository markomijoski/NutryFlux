namespace NutryFlux.Domain.Dtos;

public record RecipeDto(
    Guid Id,
    string Name,
    string? Description,
    int PreparationTimeMinutes,
    IReadOnlyList<RecipeIngredientDto> Ingredients,
    double TotalCalories);