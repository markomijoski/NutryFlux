using NutryFlux.Domain.Enums;
using NutryFlux.Domain.Models;

namespace NutryFlux.Service.Interface;

public interface IUserProfileService
{
    Task<NutriUser?> GetProfileAsync(Guid userId);
    Task<NutriUser> GetProfileNotNullAsync(Guid userId);

    Task<NutriUser> UpdateProfileAsync(Guid userId, double weightKg,
        double heightCm, int age, ActivityLevel activityLevel, Goal goal);

    Task<NutriUser> RefreshCachedTdeeAsync(Guid userId);
}