using NutryFlux.Domain.Models;

namespace NutryFlux.Repository.Interface;

public interface IIngredientRepository : IRepository<Ingredient>
{
    Task BulkInsertOrUpdateIngredientsAsync(List<Ingredient> ingredients);
}