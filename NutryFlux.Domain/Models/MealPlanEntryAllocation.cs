using NutryFlux.Domain.Common;

namespace NutryFlux.Domain.Models;

public class MealPlanEntryAllocation : BaseEntity
{
    public Guid MealPlanEntryId { get; set; }
    public MealPlanEntry MealPlanEntry { get; set; } = default!;

    public Guid IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = default!;

    public Guid InventoryItemId { get; set; }
    public InventoryItem InventoryItem { get; set; } = default!;

    public double QuantityAllocated { get; set; }
}