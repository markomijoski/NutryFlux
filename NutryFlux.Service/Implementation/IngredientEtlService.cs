using Microsoft.Extensions.Logging;
using NutryFlux.Domain.Models;
using NutryFlux.Domain.Models.Logs;
using NutryFlux.Repository.Interface;
using NutryFlux.Service.Interface;
using NutryFlux.Service.Interface.ForApiClient;

namespace NutryFlux.Service.Implementation;

public class IngredientEtlService : IEtlService
{
    private readonly IOpenFoodFactsService _openFoodFactsService;
    private readonly IIngredientRepository _ingredientRepository;
    private readonly IRepository<EtlSyncLog> _etlSyncLogRepository;
    private readonly ILogger<IngredientEtlService> _logger;

    public IngredientEtlService(IOpenFoodFactsService openFoodFactsService, IIngredientRepository ingredientRepository,
        IRepository<EtlSyncLog> etlSyncLogRepository, ILogger<IngredientEtlService> logger)
    {
        _openFoodFactsService = openFoodFactsService;
        _ingredientRepository = ingredientRepository;
        _etlSyncLogRepository = etlSyncLogRepository;
        _logger = logger;
    }

    public async Task SyncAllAsync()
    {
        var syncLog = new EtlSyncLog
        {
            JobName = "IngredientSync",
            StartedAt = DateTime.UtcNow
        };

        try
        {
            var lastRun = await _etlSyncLogRepository.GetAllAsync(
                selector: x => x,
                predicate: x => x.JobName == "IngredientSync" && x.Success == true,
                orderBy: x => x.OrderByDescending(v => v.StartedAt));

            var date = lastRun.FirstOrDefault()?.StartedAt ?? DateTime.MinValue;
            _logger.LogInformation("Starting OpenFoodFacts ETL, last successful sync at {date}", date);

            var trackedIngredients = await _ingredientRepository.GetAllAsync(
                selector: x => x,
                predicate: x => x.ExternalId != null);

            _logger.LogInformation("Found {count} tracked ingredients to refresh from OpenFoodFacts",
                trackedIngredients.Count());

            var ingredientsToUpsert = new List<Ingredient>();

            foreach (var ingredient in trackedIngredients)
            {
                var transformed = await ExtractAndTransformAsync(ingredient);

                if (transformed != null)
                {
                    ingredientsToUpsert.Add(transformed);
                }
            }

            _logger.LogInformation("Extracted and transformed {count} Ingredients", ingredientsToUpsert.Count);

            await _ingredientRepository.BulkInsertOrUpdateIngredientsAsync(ingredientsToUpsert);

            _logger.LogInformation("Successfully loaded the data");
            syncLog.Success = true;
            syncLog.CompletedAt = DateTime.UtcNow;

            _logger.LogInformation("OpenFoodFacts ETL finished successfully at {date}", syncLog.CompletedAt);
        }
        catch (Exception ex)
        {
            syncLog.Success = false;
            syncLog.ErrorMessage = ex.Message;
            syncLog.CompletedAt = DateTime.UtcNow;
            _logger.LogError(ex, "An error occured during the ETL process...");
        }
        finally
        {
            await _etlSyncLogRepository.InsertAsync(syncLog);
        }
    }

    private async Task<Ingredient?> ExtractAndTransformAsync(Ingredient existingIngredient)
    {
        var nutrition = await _openFoodFactsService.GetNutritionByBarcodeAsync(existingIngredient.ExternalId!);

        if (nutrition == null)
        {
            return null;
        }

        existingIngredient.CaloriesPer100 = nutrition.CaloriesPer100;
        existingIngredient.ProteinPer100 = nutrition.ProteinPer100;
        existingIngredient.FatPer100 = nutrition.FatPer100;
        existingIngredient.CarbsPer100 = nutrition.CarbsPer100;
        existingIngredient.LastSyncedAt = nutrition.RetrievedAt;

        return existingIngredient;
    }
}