using System.ComponentModel.DataAnnotations;
using NutryFlux.Domain.Enums;

namespace NutryFlux.Web.Request;

public record InventoryItemRequest(
    [Required] Guid UserId,
    [Required] Guid IngredientId,
    [Required][Range(0.01, double.MaxValue)] double Quantity,
    [Required] UnitOfMeasure Unit,
    [Required] DateTime PurchaseDate,
    DateTime? ExpirationDate
);

public record InventoryItemUpdateRequest(
    [Required][Range(0, double.MaxValue)] double Quantity,
    [Required] UnitOfMeasure Unit,
    DateTime? ExpirationDate
);