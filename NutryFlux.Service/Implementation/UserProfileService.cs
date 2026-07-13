using Microsoft.AspNetCore.Identity;
using NutryFlux.Domain.Enums;
using NutryFlux.Domain.Models;
using NutryFlux.Repository.Interface;
using NutryFlux.Service.Interface;

namespace NutryFlux.Service.Implementation;

public class UserProfileService : IUserProfileService
{
    private readonly UserManager<NutriUser> _userManager;
    private readonly INutritionCalculatorService _nutritionCalculatorService;

    public UserProfileService(UserManager<NutriUser> userManager,
        INutritionCalculatorService nutritionCalculatorService)
    {
        _userManager = userManager;
        _nutritionCalculatorService = nutritionCalculatorService;
    }

    public async Task<NutriUser?> GetProfileAsync(Guid userId)
    {
        return await _userManager.FindByIdAsync(userId.ToString());
    }

    public async Task<NutriUser> GetProfileNotNullAsync(Guid userId)
    {
        var result = await GetProfileAsync(userId);

        if (result == null)
        {
            throw new InvalidOperationException($"NutriUser with id {userId} not found");
        }

        return result;
    }

    public async Task<NutriUser> UpdateProfileAsync(Guid userId, double weightKg,
        double heightCm, int age, ActivityLevel activityLevel, Goal goal)
    {
        var userToUpdate = await GetProfileNotNullAsync(userId);
        userToUpdate.WeightKg = weightKg;
        userToUpdate.HeightCm = heightCm;
        userToUpdate.Age = age;
        userToUpdate.ActivityLevel = activityLevel;
        userToUpdate.Goal = goal;

        var identityResult = await _userManager.UpdateAsync(userToUpdate);

        if (!identityResult.Succeeded)
        {
            var errors = string.Join("; ", identityResult.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to update NutriUser {userId}: {errors}");
        }

        // По секоја промена на биометрија, cache-от е застарен -> веднаш го превежнуваме
        return await RefreshCachedTdeeAsync(userToUpdate.Id);
    }

    public async Task<NutriUser> RefreshCachedTdeeAsync(Guid userId)
    {
        var user = await GetProfileNotNullAsync(userId);
        var (_, tdee, _) = _nutritionCalculatorService.CalculateFull(user);

        user.CachedTdee = tdee;
        user.TdeeCalculatedAt = DateTime.UtcNow;

        var identityResult = await _userManager.UpdateAsync(user);

        if (!identityResult.Succeeded)
        {
            var errors = string.Join("; ", identityResult.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to refresh TDEE for NutriUser {userId}: {errors}");
        }

        return user;
    }
}