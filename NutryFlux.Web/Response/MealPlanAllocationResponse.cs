namespace NutryFlux.Web.Response;

public record MealPlanEntryAllocationResponse(
    Guid Id,
    Guid MealPlanEntryId,
    Guid IngredientId,
    string IngredientName,
    Guid InventoryItemId,
    double QuantityAllocated
);

public record MealPlanAllocationResultResponse(
    Guid MealPlanId,
    List<MealPlanEntryAllocationResponse> Allocations,
    List<string> Shortages
);