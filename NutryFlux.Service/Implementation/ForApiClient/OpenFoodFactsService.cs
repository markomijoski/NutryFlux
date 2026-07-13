using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NutryFlux.Domain.Configuration;
using NutryFlux.Domain.Dtos.ForETL;
using NutryFlux.Service.Interface;
using NutryFlux.Service.Interface.ForApiClient;

namespace NutryFlux.Service.Implementation.ForApiClient;

public class OpenFoodFactsService : IOpenFoodFactsService
{
    private readonly IOpenFoodFactsApiClient _apiClient;
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<OpenFoodFactsService> _logger;
    private readonly OpenFoodFactsSettings _settings;

    public OpenFoodFactsService(IOpenFoodFactsApiClient apiClient, IMemoryCache memoryCache,
        ILogger<OpenFoodFactsService> logger, IOptions<OpenFoodFactsSettings> settings)
    {
        _apiClient = apiClient;
        _memoryCache = memoryCache;
        _logger = logger;
        _settings = settings.Value;
    }

    public async Task<IngredientNutritionDto?> GetNutritionByBarcodeAsync(string barcode)
    {
        var cacheKey = $"openfoodfacts:{barcode}";

        if (_memoryCache.TryGetValue(cacheKey, out IngredientNutritionDto? cached))
        {
            _logger.LogDebug("Cache hit for barcode {barcode}", barcode);
            return cached;
        }

        var apiData = await _apiClient.GetNutritionByBarcodeAsync(barcode);

        if (apiData == null)
        {
            return null;
        }

        _memoryCache.Set(cacheKey, apiData, TimeSpan.FromMinutes(_settings.CacheExpirationMinutes));

        _logger.LogInformation(
            "Nutrition data cached for barcode {barcode}: {Calories} kcal/100g",
            barcode, apiData.CaloriesPer100);

        return apiData;
    }
    
    
}