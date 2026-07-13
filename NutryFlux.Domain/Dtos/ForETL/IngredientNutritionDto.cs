namespace NutryFlux.Domain.Dtos.ForETL;

public class IngredientNutritionDto
{
    public string? ProductName { get; set; }
    public double CaloriesPer100 { get; set; }
    public double ProteinPer100 { get; set; }
    public double FatPer100 { get; set; }
    public double CarbsPer100 { get; set; }
    public DateTime RetrievedAt { get; set; }
}