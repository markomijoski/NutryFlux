using NutryFlux.Domain.Common;
using NutryFlux.Domain.Enums;

namespace NutryFlux.Domain.Models;

public class MealPlanEntry : BaseEntity
{
    public Guid MealPlanId { get; set; }
    public MealPlan MealPlan { get; set; } = default!;

    public Guid RecipeId { get; set; }
    public Recipe Recipe { get; set; } = default!;

    public DateOnly Date { get; set; }
    public MealType MealType { get; set; }
    public double Servings { get; set; } = 1;
}