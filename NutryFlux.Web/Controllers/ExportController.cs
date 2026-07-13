using Microsoft.AspNetCore.Mvc;
using NutryFlux.Service.Interface;

namespace NutryFlux.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExportController : ControllerBase
{
    private readonly IExcelExportService _excelExportService;

    public ExportController(IExcelExportService excelExportService)
    {
        _excelExportService = excelExportService;
    }

    [HttpGet("mealplan/{mealPlanId:guid}/shopping-list")]
    public async Task<IActionResult> ExportShoppingList(Guid mealPlanId)
    {
        var bytes = await _excelExportService.ExportShoppingListToExcelAsync(mealPlanId);

        return File(
            bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"shopping-list-{mealPlanId:N}.xlsx"
        );
    }
}