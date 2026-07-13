using NutryFlux.Domain.Common;
using NutryFlux.Domain.Enums;

namespace NutryFlux.Domain.Models;

public class RecipeIngredient : BaseEntity
{
    public Guid RecipeId { get; set; }
    public Recipe Recipe { get; set; } = default!;

    public Guid IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = default!;

    public double Quantity { get; set; }
    public UnitOfMeasure Unit { get; set; }
}