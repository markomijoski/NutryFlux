using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using NutryFlux.Domain.Dtos.ForETL;
using NutryFlux.Service.Interface;
using NutryFlux.Service.Interface.ForApiClient;

namespace NutryFlux.Service.Implementation.ForApiClient;

public class OpenFoodFactsApiClient : IOpenFoodFactsApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenFoodFactsApiClient> _logger;

    public OpenFoodFactsApiClient(HttpClient httpClient, ILogger<OpenFoodFactsApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IngredientNutritionDto?> GetNutritionByBarcodeAsync(string barcode)
    {
        var url = $"product/{barcode}.json?fields=product_name,nutriments";
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<OpenFoodFactsProductResponse>();

        if (data?.Product?.Nutriments == null || data.Status != 1)
        {
            _logger.LogWarning("No OpenFoodFacts data found for barcode {barcode}", barcode);
            return null;
        }

        var nutriments = data.Product.Nutriments;

        return new IngredientNutritionDto
        {
            ProductName = data.Product.ProductName,
            CaloriesPer100 = nutriments.EnergyKcal100g ?? 0,
            ProteinPer100 = nutriments.Proteins100g ?? 0,
            FatPer100 = nutriments.Fat100g ?? 0,
            CarbsPer100 = nutriments.Carbohydrates100g ?? 0,
            RetrievedAt = DateTime.UtcNow
        };
    }
}