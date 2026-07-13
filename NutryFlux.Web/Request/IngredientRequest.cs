using System.ComponentModel.DataAnnotations;

namespace NutryFlux.Web.Request;

public record IngredientRequest(
    [Required] string Name,
    [Required][Range(0, double.MaxValue)] double CaloriesPer100,
    [Required][Range(0, double.MaxValue)] double ProteinPer100,
    [Required][Range(0, double.MaxValue)] double FatPer100,
    [Required][Range(0, double.MaxValue)] double CarbsPer100,
    string? ExternalId
);