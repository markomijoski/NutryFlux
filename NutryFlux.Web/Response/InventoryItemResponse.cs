namespace NutryFlux.Web.Response;

public record InventoryItemResponse(
    Guid Id,
    Guid IngredientId,
    string IngredientName,
    double Quantity,
    string Unit,
    DateTime PurchaseDate,
    DateTime? ExpirationDate
);