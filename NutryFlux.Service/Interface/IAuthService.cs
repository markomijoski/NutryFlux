using NutryFlux.Domain.Dtos;
using NutryFlux.Domain.Enums;

namespace NutryFlux.Service.Interface;

public interface IAuthService
{
    Task<AuthResultDto> RegisterAsync(string email, string password, double weightKg,
        double heightCm, int age, ActivityLevel activityLevel, Goal goal);

    Task<AuthResultDto> LoginAsync(string email, string password);
}