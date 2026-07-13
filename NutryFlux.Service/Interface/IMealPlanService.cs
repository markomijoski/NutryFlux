using NutryFlux.Domain.Models;

namespace NutryFlux.Service.Interface;

public interface IMealPlanService
{
    Task<List<MealPlan>> GetAllByUserIdAsync(Guid userId);
    Task<MealPlan?> GetByIdAsync(Guid id);
    Task<MealPlan> GetByIdNotNullAsync(Guid id);

    Task<MealPlan> InsertAsync(Guid userId, DateOnly startDate, DateOnly endDate);
    Task<MealPlan> UpdateAsync(Guid id, DateOnly startDate, DateOnly endDate);
    Task<MealPlan> DeleteByIdAsync(Guid id);

    Task<MealPlan?> GetActiveByUserIdAsync(Guid userId, DateOnly date);

    Task<MealPlan?> GetByIdWithDetailsAsync(Guid id);
    Task<MealPlan> GetByIdWithDetailsNotNullAsync(Guid id);
    Task<List<MealPlan>> GetAllByUserIdWithDetailsAsync(Guid userId);
}