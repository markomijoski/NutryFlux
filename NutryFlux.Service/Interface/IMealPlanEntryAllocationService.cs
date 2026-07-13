using NutryFlux.Domain.Models;

namespace NutryFlux.Service.Interface;

public interface IMealPlanEntryAllocationService
{
    Task<List<MealPlanEntryAllocation>> GetAllByMealPlanEntryIdAsync(Guid mealPlanEntryId);
    Task<MealPlanEntryAllocation?> GetByIdAsync(Guid id);
    Task<MealPlanEntryAllocation> GetByIdNotNullAsync(Guid id);

    // Креира алокација И ја одзема количината од избраниот InventoryItem batch (FEFO)
    Task<MealPlanEntryAllocation> AllocateAsync(Guid mealPlanEntryId, Guid ingredientId,
        Guid inventoryItemId, double quantityToAllocate);

    // Ја брише алокацијата И ја враќа количината назад во InventoryItem
    Task DeleteAsync(Guid id);
}