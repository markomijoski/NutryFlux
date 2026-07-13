using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NutryFlux.Domain.Dtos.ForEmail;
using NutryFlux.Domain.Models;
using NutryFlux.Service.Interface;
using NutryFlux.Service.Interface.ForEmail;

namespace NutryFlux.Service.Jobs;

public class WeeklyReportBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<WeeklyReportBackgroundService> _logger;

    public WeeklyReportBackgroundService(IServiceScopeFactory scopeFactory,
        ILogger<WeeklyReportBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _logger.LogInformation("Starting weekly report generation");
                await GenerateAndQueueReportsAsync();
                _logger.LogInformation("Weekly report generation finished");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during weekly report generation");
            }

            await Task.Delay(TimeSpan.FromDays(7), stoppingToken);
        }
    }

    private async Task GenerateAndQueueReportsAsync()
    {
        using var scope = _scopeFactory.CreateScope();

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<NutriUser>>();
        var inventoryItemService = scope.ServiceProvider.GetRequiredService<IInventoryItemService>();
        var emailQueue = scope.ServiceProvider.GetRequiredService<IEmailQueue>();

        var users = userManager.Users.ToList();

        foreach (var user in users)
        {
            if (string.IsNullOrEmpty(user.Email))
            {
                continue;
            }

            var expiringItems = await inventoryItemService.GetExpiringSoonAsync(user.Id, withinDays: 7);

            var body = BuildReportBody(user, expiringItems);

            await emailQueue.EnqueueAsync(new EmailMessage
            {
                To = user.Email,
                Subject = "NutriFlux - Неделен извештај",
                Body = body,
                IsHtml = true
            });
        }

        _logger.LogInformation("Queued weekly reports for {count} users", users.Count);
    }

    private static string BuildReportBody(NutriUser user, List<Domain.Models.InventoryItem> expiringItems)
    {
        var tdeeInfo = user.CachedTdee.HasValue
            ? $"<p>Твојата дневна калориска цел (TDEE) е <b>{user.CachedTdee:F0} kcal</b>.</p>"
            : "<p>Сè уште немаш пресметан TDEE — ажурирај го профилот за персонализирана препорака.</p>";

        var expiringHtml = expiringItems.Count == 0
            ? "<p>Немаш намирници кои истекуваат во следните 7 дена.</p>"
            : "<ul>" + string.Join("", expiringItems.Select(i =>
                $"<li>{i.Ingredient.Name} — истекува на {i.ExpirationDate:dd.MM.yyyy}</li>")) + "</ul>";

        return $"<h2>Здраво {user.UserName}!</h2>{tdeeInfo}<h3>Намирници кои наскоро истекуваат:</h3>{expiringHtml}";
    }
}