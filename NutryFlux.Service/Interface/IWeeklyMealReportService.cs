namespace NutryFlux.Service.Interface;

public interface IWeeklyMealReportService
{
    public Task GenerateAndSendReportAsync(Guid userId);
}