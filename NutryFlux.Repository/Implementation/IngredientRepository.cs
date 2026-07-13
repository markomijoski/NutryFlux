using EFCore.BulkExtensions;
using NutryFlux.Domain.Models;
using NutryFlux.Repository.Interface;

namespace NutryFlux.Repository.Implementation;

public class IngredientRepository : Repository<Ingredient>, IIngredientRepository
{
    public IngredientRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task BulkInsertOrUpdateIngredientsAsync(List<Ingredient> ingredients)
    {
        await _context.BulkInsertOrUpdateAsync(ingredients);
    }
}