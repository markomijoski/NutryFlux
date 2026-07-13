namespace NutryFlux.Web.Response;

public record IngredientResponse(
    Guid Id,
    string Name,
    double CaloriesPer100,
    double ProteinPer100,
    double FatPer100,
    double CarbsPer100,
    string? ExternalId,
    DateTime? LastSyncedAt
);