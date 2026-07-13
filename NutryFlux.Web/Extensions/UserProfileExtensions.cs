using NutryFlux.Domain.Models;
using NutryFlux.Web.Response;

namespace NutryFlux.Web.Extensions;

public static class UserProfileExtensions
{
    public static UserProfileResponse ToResponse(this NutriUser user)
    {
        return new UserProfileResponse(
            user.Id,
            user.Email ?? string.Empty,
            user.WeightKg,
            user.HeightCm,
            user.Age,
            user.ActivityLevel,
            user.Goal,
            user.CachedTdee,
            user.TdeeCalculatedAt
        );
    }
}