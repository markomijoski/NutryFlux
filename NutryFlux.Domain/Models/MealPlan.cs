using NutryFlux.Domain.Common;

namespace NutryFlux.Domain.Models;

public class MealPlan : BaseAuditableEntity<Guid>
{
    public Guid UserId { get; set; }
    public NutriUser User { get; set; } = default!;

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public ICollection<MealPlanEntry> Entries { get; set; } = new List<MealPlanEntry>();
}