using NutryFlux.Domain.Enums;

namespace NutryFlux.Domain.Dtos;

public record UserProfileDto(
    Guid Id,
    string Email,
    double WeightKg,
    double HeightCm,
    int Age,
    ActivityLevel ActivityLevel,
    Goal Goal,
    double? CachedTdee);