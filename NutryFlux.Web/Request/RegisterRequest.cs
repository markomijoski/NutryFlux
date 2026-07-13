using System.ComponentModel.DataAnnotations;
using NutryFlux.Domain.Enums;

namespace NutryFlux.Web.Request;

public record RegisterRequest(
    [Required][EmailAddress] string Email,
    [Required][MinLength(6)] string Password,
    [Required][Range(1, 500)] double WeightKg,
    [Required][Range(50, 300)] double HeightCm,
    [Required][Range(1, 120)] int Age,
    [Required] ActivityLevel ActivityLevel,
    [Required] Goal Goal
);

public record LoginRequest(
    [Required][EmailAddress] string Email,
    [Required] string Password
);