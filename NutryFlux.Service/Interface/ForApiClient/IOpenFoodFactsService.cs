using NutryFlux.Domain.Dtos.ForETL;

namespace NutryFlux.Service.Interface.ForApiClient;

public interface IOpenFoodFactsService
{
    Task<IngredientNutritionDto?> GetNutritionByBarcodeAsync(string barcode);
    
}