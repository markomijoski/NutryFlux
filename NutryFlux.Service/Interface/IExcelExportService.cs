namespace NutryFlux.Service.Interface;

public interface IExcelExportService
{
    Task<byte[]> ExportShoppingListToExcelAsync(Guid mealPlanId);
}