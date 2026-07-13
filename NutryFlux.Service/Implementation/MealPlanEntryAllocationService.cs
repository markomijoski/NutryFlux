using NutryFlux.Domain.Models;
using NutryFlux.Repository.Interface;
using NutryFlux.Service.Interface;

namespace NutryFlux.Service.Implementation;

public class MealPlanEntryAllocationService : IMealPlanEntryAllocationService
{
    private readonly IRepository<MealPlanEntryAllocation> _repository;
    private readonly IInventoryItemService _inventoryItemService;

    public MealPlanEntryAllocationService(IRepository<MealPlanEntryAllocation> repository,
        IInventoryItemService inventoryItemService)
    {
        _repository = repository;
        _inventoryItemService = inventoryItemService;
    }

    public async Task<List<MealPlanEntryAllocation>> GetAllByMealPlanEntryIdAsync(Guid mealPlanEntryId)
    {
        var result = await _repository.GetAllAsync(
            selector: x => x,
            predicate: x => x.MealPlanEntryId == mealPlanEntryId);
        return result.ToList();
    }

    public async Task<MealPlanEntryAllocation?> GetByIdAsync(Guid id)
    {
        return await _repository.Get(selector: x => x, predicate: x => x.Id == id);
    }

    public async Task<MealPlanEntryAllocation> GetByIdNotNullAsync(Guid id)
    {
        var result = await GetByIdAsync(id);

        if (result == null)
        {
            throw new InvalidOperationException($"MealPlanEntryAllocation with id {id} not found");
        }

        return result;
    }

    public async Task<MealPlanEntryAllocation> AllocateAsync(Guid mealPlanEntryId, Guid ingredientId,
        Guid inventoryItemId, double quantityToAllocate)
    {
        // Прво ја одземаме количината - ако нема доволно, ќе фрли исклучок и allocation нема да се создаде
        await _inventoryItemService.DeductQuantityAsync(inventoryItemId, quantityToAllocate);

        var allocationToInsert = new MealPlanEntryAllocation
        {
            MealPlanEntryId = mealPlanEntryId,
            IngredientId = ingredientId,
            InventoryItemId = inventoryItemId,
            QuantityAllocated = quantityToAllocate
        };

        return await _repository.InsertAsync(allocationToInsert);
    }

    public async Task DeleteAsync(Guid id)
    {
        var allocationToDelete = await GetByIdNotNullAsync(id);

        // Ја враќаме количината назад во соодветниот InventoryItem batch
        var inventoryItem = await _inventoryItemService.GetByIdNotNullAsync(allocationToDelete.InventoryItemId);
        await _inventoryItemService.UpdateAsync(
            id: inventoryItem.Id,
            quantity: inventoryItem.Quantity + allocationToDelete.QuantityAllocated,
            unit: inventoryItem.Unit,
            expirationDate: inventoryItem.ExpirationDate);

        await _repository.DeleteAsync(allocationToDelete);
    }
}