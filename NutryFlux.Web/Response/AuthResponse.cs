namespace NutryFlux.Web.Response;

public record AuthResponse(
    Guid UserId,
    string Email,
    string Token,
    DateTime ExpiresAt
);