namespace NutryFlux.Domain.Dtos;

public class AuthResultDto
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = default!;
    public string Token { get; set; } = default!;
    public DateTime ExpiresAt { get; set; }
}