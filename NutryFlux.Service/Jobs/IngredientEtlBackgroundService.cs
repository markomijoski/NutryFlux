using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NutryFlux.Service.Interface;
using Microsoft.Extensions.Hosting;

namespace NutryFlux.Service.Jobs;

public class IngredientEtlBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<IngredientEtlBackgroundService> _logger;

    public IngredientEtlBackgroundService(IServiceScopeFactory serviceScopeFactory,
        ILogger<IngredientEtlBackgroundService> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IEtlService>();

            try
            {
                _logger.LogInformation("Starting OpenFoodFacts Ingredient ETL job");
                await service.SyncAllAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during Ingredient ETL job");
            }

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}