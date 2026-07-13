using NutryFlux.Service.Interface;
using NutryFlux.Web.Extensions;
using NutryFlux.Web.Request;
using NutryFlux.Web.Response;

namespace NutryFlux.Web.Mappers;

public class UserProfileMapper
{
    private readonly IUserProfileService _userProfileService;

    public UserProfileMapper(IUserProfileService userProfileService)
    {
        _userProfileService = userProfileService;
    }

    public async Task<UserProfileResponse?> GetProfileAsync(Guid userId)
    {
        var result = await _userProfileService.GetProfileAsync(userId);
        return result?.ToResponse();
    }

    public async Task<UserProfileResponse> UpdateProfileAsync(Guid userId, UserProfileRequest request)
    {
        var result = await _userProfileService.UpdateProfileAsync(
            userId,
            request.WeightKg,
            request.HeightCm,
            request.Age,
            request.ActivityLevel,
            request.Goal);

        return result.ToResponse();
    }

    public async Task<UserProfileResponse> RefreshTdeeAsync(Guid userId)
    {
        var result = await _userProfileService.RefreshCachedTdeeAsync(userId);
        return result.ToResponse();
    }
}