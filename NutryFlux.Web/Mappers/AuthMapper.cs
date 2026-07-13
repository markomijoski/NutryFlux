using NutryFlux.Service.Interface;
using NutryFlux.Web.Extensions;
using NutryFlux.Web.Request;
using NutryFlux.Web.Response;

namespace NutryFlux.Web.Mappers;

public class AuthMapper
{
    private readonly IAuthService _authService;

    public AuthMapper(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(
            request.Email, request.Password, request.WeightKg,
            request.HeightCm, request.Age, request.ActivityLevel, request.Goal);

        return result.ToResponse();
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var result = await _authService.LoginAsync(request.Email, request.Password);
        return result.ToResponse();
    }
}