using NutryFlux.Domain.Dtos.ForETL;

namespace NutryFlux.Service.Interface.ForApiClient;

public interface IOpenFoodFactsApiClient
{
    Task<IngredientNutritionDto?> GetNutritionByBarcodeAsync(string barcode);
   
}

