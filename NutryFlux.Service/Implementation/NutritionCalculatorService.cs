using NutryFlux.Domain.Enums;
using NutryFlux.Domain.Models;
using NutryFlux.Service.Interface;

namespace NutryFlux.Service.Implementation;

public class NutritionCalculatorService : INutritionCalculatorService
{
    // Mifflin-St Jeor (претпоставка: не разликуваме пол засега; ако додадеш Gender подоцна, +5/-161 offset)
    public double CalculateBmr(double weightKg, double heightCm, int age)
    {
        return (10 * weightKg) + (6.25 * heightCm) - (5 * age);
    }

    public double CalculateTdee(double bmr, ActivityLevel activityLevel)
    {
        var multiplier = activityLevel switch
        {
            ActivityLevel.Sedentary => 1.2,
            ActivityLevel.LightlyActive => 1.375,
            ActivityLevel.ModeratelyActive => 1.55,
            ActivityLevel.VeryActive => 1.725,
            ActivityLevel.ExtraActive => 1.9,
            _ => 1.2
        };

        return bmr * multiplier;
    }

    public double CalculateRecommendedCalories(double tdee, Goal goal)
    {
        return goal switch
        {
            Goal.WeightLoss => tdee - 500,
            Goal.Maintenance => tdee,
            Goal.MuscleGain => tdee + 300,
            _ => tdee
        };
    }

    public (double Bmr, double Tdee, double RecommendedCalories) CalculateFull(NutriUser user)
    {
        var bmr = CalculateBmr(user.WeightKg, user.HeightCm, user.Age);
        var tdee = CalculateTdee(bmr, user.ActivityLevel);
        var recommended = CalculateRecommendedCalories(tdee, user.Goal);

        return (bmr, tdee, recommended);
    }
}