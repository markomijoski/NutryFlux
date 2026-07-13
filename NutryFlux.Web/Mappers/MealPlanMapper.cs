using NutryFlux.Domain.Models;
using NutryFlux.Service.Interface;
using NutryFlux.Web.Extensions;
using NutryFlux.Web.Request;
using NutryFlux.Web.Response;

namespace NutryFlux.Web.Mappers;

public class MealPlanMapper
{
    private readonly IMealPlanService _mealPlanService;
    private readonly IMealPlanEntryService _mealPlanEntryService;
    private readonly IMealPlanEntryAllocationService _allocationService;
    private readonly IInventoryItemService _inventoryItemService;
    private readonly IRecipeService _recipeService;
    private readonly IUserProfileService _userProfileService;
    private readonly INutritionCalculatorService _nutritionCalculatorService;

    public MealPlanMapper(IMealPlanService mealPlanService, IMealPlanEntryService mealPlanEntryService,
        IMealPlanEntryAllocationService allocationService, IInventoryItemService inventoryItemService,
        IRecipeService recipeService, IUserProfileService userProfileService,
        INutritionCalculatorService nutritionCalculatorService)
    {
        _mealPlanService = mealPlanService;
        _mealPlanEntryService = mealPlanEntryService;
        _allocationService = allocationService;
        _inventoryItemService = inventoryItemService;
        _recipeService = recipeService;
        _userProfileService = userProfileService;
        _nutritionCalculatorService = nutritionCalculatorService;
    }

    private async Task<MealPlanResponse> BuildResponseAsync(MealPlan mealPlan)
    {
        var entryResponses = new List<MealPlanEntryResponse>();

        foreach (var entry in mealPlan.Entries)
        {
            var recipeCalories = entry.Recipe.RecipeIngredients.Sum(ri =>
                (ri.Ingredient.CaloriesPer100 / 100) * ri.Quantity);

            entryResponses.Add(entry.ToResponse(recipeCalories));
        }

        double? targetDailyCalories = null;
        var user = await _userProfileService.GetProfileAsync(mealPlan.UserId);

        if (user?.CachedTdee != null)
        {
            targetDailyCalories = _nutritionCalculatorService.CalculateRecommendedCalories(
                user.CachedTdee.Value, user.Goal);
        }

        return mealPlan.ToResponse(entryResponses, targetDailyCalories);
    }

    public async Task<List<MealPlanResponse>> GetAllByUserIdAsync(Guid userId)
    {
        var mealPlans = await _mealPlanService.GetAllByUserIdWithDetailsAsync(userId);
        var responses = new List<MealPlanResponse>();

        foreach (var mealPlan in mealPlans)
        {
            responses.Add(await BuildResponseAsync(mealPlan));
        }

        return responses;
    }

    public async Task<MealPlanResponse?> GetByIdAsync(Guid id)
    {
        var mealPlan = await _mealPlanService.GetByIdWithDetailsAsync(id);
        return mealPlan == null ? null : await BuildResponseAsync(mealPlan);
    }

    public async Task<MealPlanResponse> InsertAsync(MealPlanRequest request)
    {
        var mealPlan = await _mealPlanService.InsertAsync(request.UserId, request.StartDate, request.EndDate);

        foreach (var entryRequest in request.Entries)
        {
            await _mealPlanEntryService.InsertAsync(mealPlan.Id, entryRequest.RecipeId,
                entryRequest.Date, entryRequest.MealType, entryRequest.Servings);
        }

        var result = await _mealPlanService.GetByIdWithDetailsNotNullAsync(mealPlan.Id);
        return await BuildResponseAsync(result);
    }

    public async Task<MealPlanResponse> UpdateAsync(Guid id, MealPlanRequest request)
    {
        await _mealPlanService.UpdateAsync(id, request.StartDate, request.EndDate);

        var existingEntries = await _mealPlanEntryService.GetAllByMealPlanIdAsync(id);

        foreach (var existing in existingEntries)
        {
            await _mealPlanEntryService.DeleteByIdAsync(existing.Id);
        }

        foreach (var entryRequest in request.Entries)
        {
            await _mealPlanEntryService.InsertAsync(id, entryRequest.RecipeId,
                entryRequest.Date, entryRequest.MealType, entryRequest.Servings);
        }

        var result = await _mealPlanService.GetByIdWithDetailsNotNullAsync(id);
        return await BuildResponseAsync(result);
    }

    public async Task<MealPlanResponse> DeleteAsync(Guid id)
    {
        var mealPlan = await _mealPlanService.GetByIdWithDetailsNotNullAsync(id);
        var response = await BuildResponseAsync(mealPlan);

        await _mealPlanService.DeleteByIdAsync(id);

        return response;
    }

    public async Task<MealPlanResponse?> GetActiveByUserIdAsync(Guid userId, DateOnly date)
    {
        var mealPlan = await _mealPlanService.GetActiveByUserIdAsync(userId, date);
        return mealPlan == null ? null : await BuildResponseAsync(mealPlan);
    }

    public async Task<MealPlanAllocationResultResponse> AllocateInventoryAsync(Guid mealPlanId)
    {
        var mealPlan = await _mealPlanService.GetByIdWithDetailsNotNullAsync(mealPlanId);

        var allocations = new List<MealPlanEntryAllocationResponse>();
        var shortages = new List<string>();

        foreach (var entry in mealPlan.Entries)
        {
            foreach (var recipeIngredient in entry.Recipe.RecipeIngredients)
            {
                var requiredQuantity = recipeIngredient.Quantity * entry.Servings;
                var remaining = requiredQuantity;

                var fefoBatches = await _inventoryItemService.GetFefoBatchesAsync(
                    mealPlan.UserId, recipeIngredient.IngredientId);

                foreach (var batch in fefoBatches)
                {
                    if (remaining <= 0)
                    {
                        break;
                    }

                    var quantityFromBatch = Math.Min(remaining, batch.Quantity);

                    var allocation = await _allocationService.AllocateAsync(
                        entry.Id, recipeIngredient.IngredientId, batch.Id, quantityFromBatch);

                    allocations.Add(allocation.ToResponse());
                    remaining -= quantityFromBatch;
                }

                if (remaining > 0)
                {
                    shortages.Add(
                        $"Недоволна количина за '{recipeIngredient.Ingredient.Name}' " +
                        $"(потребно уште {remaining} за {entry.Date}, {entry.MealType})");
                }
            }
        }

        return new MealPlanAllocationResultResponse(mealPlanId, allocations, shortages);
    }
}