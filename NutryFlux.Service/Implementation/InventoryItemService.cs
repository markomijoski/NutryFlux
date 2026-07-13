using Microsoft.EntityFrameworkCore;
using NutryFlux.Domain.Enums;
using NutryFlux.Domain.Models;
using NutryFlux.Repository.Interface;
using NutryFlux.Service.Interface;

namespace NutryFlux.Service.Implementation;

public class InventoryItemService : IInventoryItemService
{
    private readonly IRepository<InventoryItem> _repository;

    public InventoryItemService(IRepository<InventoryItem> repository)
    {
        _repository = repository;
    }

    public async Task<List<InventoryItem>> GetAllByUserIdAsync(Guid userId)
    {
        var result = await _repository.GetAllAsync(
            selector: x => x,
            predicate: x => x.UserId == userId);
        return result.ToList();
    }

    public async Task<InventoryItem?> GetByIdAsync(Guid id)
    {
        return await _repository.Get(selector: x => x, predicate: x => x.Id == id);
    }

    public async Task<InventoryItem> GetByIdNotNullAsync(Guid id)
    {
        var result = await GetByIdAsync(id);

        if (result == null)
        {
            throw new InvalidOperationException($"InventoryItem with id {id} not found");
        }

        return result;
    }

    public async Task<InventoryItem> InsertAsync(Guid userId, Guid ingredientId, double quantity,
        UnitOfMeasure unit, DateTime purchaseDate, DateTime? expirationDate)
    {
        var itemToInsert = new InventoryItem
        {
            UserId = userId,
            IngredientId = ingredientId,
            Quantity = quantity,
            Unit = unit,
            PurchaseDate = purchaseDate,
            ExpirationDate = expirationDate
        };

        return await _repository.InsertAsync(itemToInsert);
    }

    public async Task<InventoryItem> UpdateAsync(Guid id, double quantity, UnitOfMeasure unit, DateTime? expirationDate)
    {
        var itemToUpdate = await GetByIdNotNullAsync(id);
        itemToUpdate.Quantity = quantity;
        itemToUpdate.Unit = unit;
        itemToUpdate.ExpirationDate = expirationDate;

        return await _repository.UpdateAsync(itemToUpdate);
    }

    public async Task<InventoryItem> DeleteByIdAsync(Guid id)
    {
        var itemToDelete = await GetByIdNotNullAsync(id);
        return await _repository.DeleteAsync(itemToDelete);
    }

    public async Task<List<InventoryItem>> GetExpiringSoonAsync(Guid userId, int withinDays)
    {
        var threshold = DateTime.UtcNow.AddDays(withinDays);

        var result = await _repository.GetAllAsync(
            selector: x => x,
            predicate: x => x.UserId == userId
                && x.ExpirationDate != null
                && x.ExpirationDate <= threshold);

        return result.OrderBy(x => x.ExpirationDate).ToList();
    }

    public async Task<List<InventoryItem>> GetFefoBatchesAsync(Guid userId, Guid ingredientId)
    {
        var result = await _repository.GetAllAsync(
            selector: x => x,
            predicate: x => x.UserId == userId
                && x.IngredientId == ingredientId
                && x.Quantity > 0);

        // First-Expired-First-Out: batch-от без датум на истек оди на крај (се смета за "трае долго")
        return result
            .OrderBy(x => x.ExpirationDate ?? DateTime.MaxValue)
            .ToList();
    }

    // Се повикува од Suggestion Engine кога се "троши" количина при генерирање MealPlan
    public async Task<InventoryItem> DeductQuantityAsync(Guid id, double quantityToDeduct)
    {
        var itemToUpdate = await GetByIdNotNullAsync(id);

        if (quantityToDeduct > itemToUpdate.Quantity)
        {
            throw new InvalidOperationException(
                $"Cannot deduct {quantityToDeduct} from InventoryItem {id}, only {itemToUpdate.Quantity} available");
        }

        itemToUpdate.Quantity -= quantityToDeduct;

        return await _repository.UpdateAsync(itemToUpdate);
    }
    
    public async Task<InventoryItem?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _repository.Get(
            selector: x => x,
            predicate: x => x.Id == id,
            include: x => x.Include(i => i.Ingredient));
    }

    public async Task<InventoryItem> GetByIdWithDetailsNotNullAsync(Guid id)
    {
        var result = await GetByIdWithDetailsAsync(id);

        if (result == null)
        {
            throw new InvalidOperationException($"InventoryItem with id {id} not found");
        }

        return result;
    }
    
    public async Task<List<InventoryItem>> GetAllByUserIdWithDetailsAsync(Guid userId)
    {
        var result = await _repository.GetAllAsync(
            selector: x => x,
            predicate: x => x.UserId == userId,
            include: x => x.Include(i => i.Ingredient));

        return result.ToList();
    }
}