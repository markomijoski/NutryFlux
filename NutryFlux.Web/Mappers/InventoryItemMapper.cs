using NutryFlux.Service.Interface;
using NutryFlux.Web.Extensions;
using NutryFlux.Web.Request;
using NutryFlux.Web.Response;

namespace NutryFlux.Web.Mappers;

public class InventoryItemMapper
{
    private readonly IInventoryItemService _inventoryItemService;

    public InventoryItemMapper(IInventoryItemService inventoryItemService)
    {
        _inventoryItemService = inventoryItemService;
    }

    public async Task<List<InventoryItemResponse>> GetAllByUserIdAsync(Guid userId)
    {
        var result = await _inventoryItemService.GetAllByUserIdWithDetailsAsync(userId);
        return result.ToResponse();
    }

    public async Task<InventoryItemResponse?> GetByIdAsync(Guid id)
    {
        var result = await _inventoryItemService.GetByIdWithDetailsAsync(id);
        return result?.ToResponse();
    }

    public async Task<InventoryItemResponse> InsertAsync(InventoryItemRequest request)
    {
        var inserted = await _inventoryItemService.InsertAsync(
            request.UserId,
            request.IngredientId,
            request.Quantity,
            request.Unit,
            request.PurchaseDate,
            request.ExpirationDate);

        var result = await _inventoryItemService.GetByIdWithDetailsNotNullAsync(inserted.Id);
        return result.ToResponse();
    }

    public async Task<InventoryItemResponse> UpdateAsync(Guid id, InventoryItemUpdateRequest request)
    {
        await _inventoryItemService.UpdateAsync(
            id,
            request.Quantity,
            request.Unit,
            request.ExpirationDate);

        var result = await _inventoryItemService.GetByIdWithDetailsNotNullAsync(id);
        return result.ToResponse();
    }

    public async Task<InventoryItemResponse> DeleteAsync(Guid id)
    {
        var result = await _inventoryItemService.DeleteByIdAsync(id);
        return result.ToResponse();
    }

    public async Task<List<InventoryItemResponse>> GetExpiringSoonAsync(Guid userId, int withinDays)
    {
        var result = await _inventoryItemService.GetExpiringSoonAsync(userId, withinDays);
        return result.ToResponse();
    }

    public async Task<List<InventoryItemResponse>> GetFefoBatchesAsync(Guid userId, Guid ingredientId)
    {
        var result = await _inventoryItemService.GetFefoBatchesAsync(userId, ingredientId);
        return result.ToResponse();
    }
}