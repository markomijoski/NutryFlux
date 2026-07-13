namespace NutryFlux.Domain.Dtos;

public record IngredientDto(
    Guid Id,
    string Name,
    double CaloriesPer100,
    double ProteinPer100,
    double FatPer100,
    double CarbsPer100);
