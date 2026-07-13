using ClosedXML.Excel;
using NutryFlux.Service.Interface;

namespace NutryFlux.Service.Implementation;

public class ExcelExportService : IExcelExportService
{
    private readonly IMealPlanService _mealPlanService;
    private readonly IInventoryItemService _inventoryItemService;

    public ExcelExportService(IMealPlanService mealPlanService, IInventoryItemService inventoryItemService)
    {
        _mealPlanService = mealPlanService;
        _inventoryItemService = inventoryItemService;
    }

    public async Task<byte[]> ExportShoppingListToExcelAsync(Guid mealPlanId)
    {
        var mealPlan = await _mealPlanService.GetByIdWithDetailsNotNullAsync(mealPlanId);

        // Сумирај потребна количина по Ingredient низ сите entries
        var requiredByIngredient = new Dictionary<Guid, (string Name, double Quantity, string Unit)>();

        foreach (var entry in mealPlan.Entries)
        {
            foreach (var ri in entry.Recipe.RecipeIngredients)
            {
                var needed = ri.Quantity * entry.Servings;

                if (requiredByIngredient.TryGetValue(ri.IngredientId, out var existing))
                {
                    requiredByIngredient[ri.IngredientId] = (existing.Name, existing.Quantity + needed, existing.Unit);
                }
                else
                {
                    requiredByIngredient[ri.IngredientId] = (ri.Ingredient.Name, needed, ri.Unit.ToString());
                }
            }
        }

        // Пресметај недостасувачка количина наспроти Inventory
        var shoppingList = new List<(string Name, double Missing, string Unit)>();

        foreach (var (ingredientId, data) in requiredByIngredient)
        {
            var availableBatches = await _inventoryItemService.GetFefoBatchesAsync(mealPlan.UserId, ingredientId);
            var availableQuantity = availableBatches.Sum(b => b.Quantity);
            var missing = data.Quantity - availableQuantity;

            Console.WriteLine($"[DEBUG] {data.Name}: required={data.Quantity}, available={availableQuantity}, missing={missing}");

            if (missing > 0)
            {
                shoppingList.Add((data.Name, missing, data.Unit));
            }
        }

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Shopping List");

        var headers = new[] { "Ingredient", "Missing Quantity", "Unit" };
        for (var i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
        }

        var headerRange = ws.Range(1, 1, 1, headers.Length);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#22C55E");
        headerRange.Style.Font.FontColor = XLColor.White;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        var row = 2;
        foreach (var item in shoppingList.OrderBy(x => x.Name))
        {
            ws.Cell(row, 1).Value = item.Name;
            ws.Cell(row, 2).Value = Math.Round(item.Missing, 2);
            ws.Cell(row, 3).Value = item.Unit;
            row++;
        }

        ws.Columns().AdjustToContents();
        ws.RangeUsed()?.SetAutoFilter();
        ws.SheetView.FreezeRows(1);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}