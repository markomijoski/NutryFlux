using NutryFlux.Domain.Enums;

namespace NutryFlux.Web.Response;

public record UserProfileResponse(
    Guid Id,
    string Email,
    double WeightKg,
    double HeightCm,
    int Age,
    ActivityLevel ActivityLevel,
    Goal Goal,
    double? CachedTdee,
    DateTime? TdeeCalculatedAt
);