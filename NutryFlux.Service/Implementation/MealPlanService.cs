using Microsoft.EntityFrameworkCore;
using NutryFlux.Domain.Models;
using NutryFlux.Repository.Interface;
using NutryFlux.Service.Interface;

namespace NutryFlux.Service.Implementation;

public class MealPlanService : IMealPlanService
{
    private readonly IRepository<MealPlan> _repository;

    public MealPlanService(IRepository<MealPlan> repository)
    {
        _repository = repository;
    }

    public async Task<List<MealPlan>> GetAllByUserIdAsync(Guid userId)
    {
        var result = await _repository.GetAllAsync(
            selector: x => x,
            predicate: x => x.UserId == userId);
        return result.ToList();
    }

    public async Task<MealPlan?> GetByIdAsync(Guid id)
    {
        return await _repository.Get(selector: x => x, predicate: x => x.Id == id);
    }

    public async Task<MealPlan> GetByIdNotNullAsync(Guid id)
    {
        var result = await GetByIdAsync(id);

        if (result == null)
        {
            throw new InvalidOperationException($"MealPlan with id {id} not found");
        }

        return result;
    }

    public async Task<MealPlan> InsertAsync(Guid userId, DateOnly startDate, DateOnly endDate)
    {
        var planToInsert = new MealPlan
        {
            UserId = userId,
            StartDate = startDate,
            EndDate = endDate
        };

        return await _repository.InsertAsync(planToInsert);
    }

    public async Task<MealPlan> UpdateAsync(Guid id, DateOnly startDate, DateOnly endDate)
    {
        var planToUpdate = await GetByIdNotNullAsync(id);
        planToUpdate.StartDate = startDate;
        planToUpdate.EndDate = endDate;

        return await _repository.UpdateAsync(planToUpdate);
    }

    public async Task<MealPlan> DeleteByIdAsync(Guid id)
    {
        var planToDelete = await GetByIdNotNullAsync(id);
        return await _repository.DeleteAsync(planToDelete);
    }

    public async Task<MealPlan?> GetActiveByUserIdAsync(Guid userId, DateOnly date)
    {
        return await _repository.Get(
            selector: x => x,
            predicate: x => x.UserId == userId && x.StartDate <= date && x.EndDate >= date);
    }
    public async Task<MealPlan?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _repository.Get(
            selector: x => x,
            predicate: x => x.Id == id,
            include: x => x.Include(mp => mp.Entries)
                .ThenInclude(e => e.Recipe)
                .ThenInclude(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient));
    }

    public async Task<MealPlan> GetByIdWithDetailsNotNullAsync(Guid id)
    {
        var result = await GetByIdWithDetailsAsync(id);

        if (result == null)
        {
            throw new InvalidOperationException($"MealPlan with id {id} not found");
        }

        return result;
    }

    public async Task<List<MealPlan>> GetAllByUserIdWithDetailsAsync(Guid userId)
    {
        var result = await _repository.GetAllAsync(
            selector: x => x,
            predicate: x => x.UserId == userId,
            include: x => x.Include(mp => mp.Entries)
                .ThenInclude(e => e.Recipe)
                .ThenInclude(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient));

        return result.ToList();
    }
}