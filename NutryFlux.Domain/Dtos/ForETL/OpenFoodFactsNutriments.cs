using System.Text.Json.Serialization;

namespace NutryFlux.Domain.Dtos.ForETL;

public class OpenFoodFactsNutriments
{
    [JsonPropertyName("energy-kcal_100g")]
    public double? EnergyKcal100g { get; set; }

    [JsonPropertyName("proteins_100g")]
    public double? Proteins100g { get; set; }

    [JsonPropertyName("fat_100g")]
    public double? Fat100g { get; set; }

    [JsonPropertyName("carbohydrates_100g")]
    public double? Carbohydrates100g { get; set; }
}