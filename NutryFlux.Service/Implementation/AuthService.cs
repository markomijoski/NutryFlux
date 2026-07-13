using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NutryFlux.Domain.Configuration;
using NutryFlux.Domain.Dtos;
using NutryFlux.Domain.Enums;
using NutryFlux.Domain.Models;
using NutryFlux.Service.Interface;

namespace NutryFlux.Service.Implementation;

public class AuthService : IAuthService
{
    private readonly UserManager<NutriUser> _userManager;
    private readonly SignInManager<NutriUser> _signInManager;
    private readonly JwtSettings _jwtSettings;
    private readonly IUserProfileService _userProfileService;

    public AuthService(UserManager<NutriUser> userManager, SignInManager<NutriUser> signInManager,
        IOptions<JwtSettings> jwtSettings, IUserProfileService userProfileService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtSettings = jwtSettings.Value;
        _userProfileService = userProfileService;
    }

    public async Task<AuthResultDto> RegisterAsync(string email, string password, double weightKg,
        double heightCm, int age, ActivityLevel activityLevel, Goal goal)
    {
        var user = new NutriUser
        {
            UserName = email,
            Email = email,
            WeightKg = weightKg,
            HeightCm = heightCm,
            Age = age,
            ActivityLevel = activityLevel,
            Goal = goal
        };

        var result = await _userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Registration failed: {errors}");
        }

        await _userProfileService.RefreshCachedTdeeAsync(user.Id);

        return BuildAuthResult(user.Id, user.Email!);
    }

    public async Task<AuthResultDto> LoginAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: false);

        if (!result.Succeeded)
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        return BuildAuthResult(user.Id, user.Email!);
    }

    private AuthResultDto BuildAuthResult(Guid userId, string email)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new AuthResultDto
        {
            UserId = userId,
            Email = email,
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expiresAt
        };
    }
}