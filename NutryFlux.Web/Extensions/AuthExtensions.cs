using NutryFlux.Domain.Dtos;
using NutryFlux.Web.Response;

namespace NutryFlux.Web.Extensions;

public static class AuthExtensions
{
    public static AuthResponse ToResponse(this AuthResultDto dto)
    {
        return new AuthResponse(
            dto.UserId,
            dto.Email,
            dto.Token,
            dto.ExpiresAt
        );
    }
}