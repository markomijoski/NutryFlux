using NutryFlux.Domain.Common;
using NutryFlux.Domain.Enums;

namespace NutryFlux.Domain.Models;

public class InventoryItem : BaseAuditableEntity<Guid>
{
    public Guid UserId { get; set; }
    public NutriUser User { get; set; } = default!;

    public Guid IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = default!;

    public double Quantity { get; set; }
    public UnitOfMeasure Unit { get; set; }

    public DateTime PurchaseDate { get; set; }
    public DateTime? ExpirationDate { get; set; }
}