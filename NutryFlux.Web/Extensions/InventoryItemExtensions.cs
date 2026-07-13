using NutryFlux.Domain.Models;
using NutryFlux.Web.Response;

namespace NutryFlux.Web.Extensions;

public static class InventoryItemExtensions
{
    public static InventoryItemResponse ToResponse(this InventoryItem item)
    {
        return new InventoryItemResponse(
            item.Id,
            item.IngredientId,
            item.Ingredient.Name,
            item.Quantity,
            item.Unit.ToString(),
            item.PurchaseDate,
            item.ExpirationDate
        );
    }

    public static List<InventoryItemResponse> ToResponse(this List<InventoryItem> items)
    {
        return items.Select(x => x.ToResponse()).ToList();
    }
}