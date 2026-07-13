using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NutryFlux.Domain.Models;
using NutryFlux.Domain.Models.Logs;

namespace NutryFlux.Repository;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<NutriUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<RecipeIngredient> RecipeIngredients { get; set; }
    public DbSet<InventoryItem> InventoryItems { get; set; }
    public DbSet<MealPlan> MealPlans { get; set; }
    public DbSet<MealPlanEntry> MealPlanEntries { get; set; }
    public DbSet<EtlSyncLog> EtlSyncLogs { get; set; }
    public DbSet<MealPlanEntryAllocation> MealPlanEntryAllocations { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<RecipeIngredient>(entity =>
        {
            entity.HasIndex(x => new { x.RecipeId, x.IngredientId }).IsUnique();

            entity.HasOne(x => x.Recipe)
                .WithMany(r => r.RecipeIngredients)
                .HasForeignKey(x => x.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Ingredient)
                .WithMany(i => i.RecipeIngredients)
                .HasForeignKey(x => x.IngredientId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<InventoryItem>(entity =>
        {
            entity.HasOne(x => x.User)
                .WithMany(u => u.InventoryItems)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Ingredient)
                .WithMany(i => i.InventoryItems)
                .HasForeignKey(x => x.IngredientId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<MealPlan>(entity =>
        {
            entity.HasOne(x => x.User)
                .WithMany(u => u.MealPlans)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<MealPlanEntry>(entity =>
        {
            entity.HasOne(x => x.MealPlan)
                .WithMany(mp => mp.Entries)
                .HasForeignKey(x => x.MealPlanId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Recipe)
                .WithMany(r => r.MealPlanEntries)
                .HasForeignKey(x => x.RecipeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Ingredient>(entity => { entity.HasIndex(x => x.ExternalId).IsUnique(false); });

        builder.Entity<MealPlanEntryAllocation>(entity =>
        {
            entity.HasOne(x => x.MealPlanEntry)
                .WithMany()
                .HasForeignKey(x => x.MealPlanEntryId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Ingredient)
                .WithMany()
                .HasForeignKey(x => x.IngredientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.InventoryItem)
                .WithMany()
                .HasForeignKey(x => x.InventoryItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
// dotnet ef migrations add InitialCreate --project NutryFlux.Repository --startup-project NutryFlux.Web 
// dotnet ef database update --project NutryFlux.Repository --startup-project NutryFlux.Web