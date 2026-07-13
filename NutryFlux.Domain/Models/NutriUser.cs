using Microsoft.AspNetCore.Identity;
using NutryFlux.Domain.Enums;

namespace NutryFlux.Domain.Models;

public class NutriUser : IdentityUser<Guid>
{
    public double WeightKg { get; set; }
    public double HeightCm { get; set; }
    public int Age { get; set; }
    public ActivityLevel ActivityLevel { get; set; }
    public Goal Goal { get; set; }

    public double? CachedTdee { get; set; }
    public DateTime? TdeeCalculatedAt { get; set; }

    public ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();
    public ICollection<MealPlan> MealPlans { get; set; } = new List<MealPlan>();
}