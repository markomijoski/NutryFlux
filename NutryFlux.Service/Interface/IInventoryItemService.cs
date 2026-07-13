using NutryFlux.Domain.Enums;
using NutryFlux.Domain.Models;

namespace NutryFlux.Service.Interface;

public interface IInventoryItemService
{
    Task<List<InventoryItem>> GetAllByUserIdAsync(Guid userId);
    Task<InventoryItem?> GetByIdAsync(Guid id);
    Task<InventoryItem> GetByIdNotNullAsync(Guid id);

    Task<InventoryItem> InsertAsync(Guid userId, Guid ingredientId, double quantity,
        UnitOfMeasure unit, DateTime purchaseDate, DateTime? expirationDate);

    Task<InventoryItem> UpdateAsync(Guid id, double quantity, UnitOfMeasure unit, DateTime? expirationDate);
    Task<InventoryItem> DeleteByIdAsync(Guid id);

    Task<List<InventoryItem>> GetExpiringSoonAsync(Guid userId, int withinDays);

    // FEFO: враќа ги batch-овите за конкретна намирница, сортирани по ExpirationDate ASC
    Task<List<InventoryItem>> GetFefoBatchesAsync(Guid userId, Guid ingredientId);

    Task<InventoryItem> DeductQuantityAsync(Guid id, double quantityToDeduct);
    
    Task<InventoryItem?> GetByIdWithDetailsAsync(Guid id);
    Task<InventoryItem> GetByIdWithDetailsNotNullAsync(Guid id);
    
    Task<List<InventoryItem>> GetAllByUserIdWithDetailsAsync(Guid userId);
}