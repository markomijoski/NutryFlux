using NutryFlux.Domain.Enums;
using NutryFlux.Domain.Models;

namespace NutryFlux.Service.Interface;

public interface INutritionCalculatorService
{
    double CalculateBmr(double weightKg, double heightCm, int age);
    double CalculateTdee(double bmr, ActivityLevel activityLevel);
    double CalculateRecommendedCalories(double tdee, Goal goal);
    (double Bmr, double Tdee, double RecommendedCalories) CalculateFull(NutriUser user);
}