using NutryFlux.Domain.Common;

namespace NutryFlux.Domain.Models;

public class Recipe : BaseAuditableEntity<Guid>
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public int PreparationTimeMinutes { get; set; }
    public string? Instructions { get; set; }

    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
    public ICollection<MealPlanEntry> MealPlanEntries { get; set; } = new List<MealPlanEntry>();
}