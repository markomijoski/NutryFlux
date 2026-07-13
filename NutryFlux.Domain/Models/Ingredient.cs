using NutryFlux.Domain.Common;

namespace NutryFlux.Domain.Models;

public class Ingredient : BaseAuditableEntity<Guid>
{
    public string Name { get; set; } = default!;

    public double CaloriesPer100 { get; set; }
    public double ProteinPer100 { get; set; }
    public double FatPer100 { get; set; }
    public double CarbsPer100 { get; set; }

    public string? ExternalId { get; set; }
    public DateTime? LastSyncedAt { get; set; }

    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
    public ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();
}