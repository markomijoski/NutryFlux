using NutryFlux.Domain.Enums;

namespace NutryFlux.Domain.Dtos;

public record TdeeResultDto(
    double Bmr,
    double Tdee,
    double RecommendedDailyCalories,
    Goal Goal);