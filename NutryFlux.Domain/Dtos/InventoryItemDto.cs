using NutryFlux.Domain.Enums;

namespace NutryFlux.Domain.Dtos;

public record InventoryItemDto(
    Guid Id,
    Guid IngredientId,
    string IngredientName,
    double Quantity,
    UnitOfMeasure Unit,
    DateTime? ExpirationDate);