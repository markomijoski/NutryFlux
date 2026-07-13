using NutryFlux.Domain.Dtos.ForETL;
using NutryFlux.Domain.Models;
using NutryFlux.Web.Response;

namespace NutryFlux.Web.Extensions;

public static class IngredientExtensions
{
    public static IngredientResponse ToResponse(this Ingredient ingredient)
    {
        return new IngredientResponse(
            ingredient.Id,
            ingredient.Name,
            ingredient.CaloriesPer100,
            ingredient.ProteinPer100,
            ingredient.FatPer100,
            ingredient.CarbsPer100,
            ingredient.ExternalId,
            ingredient.LastSyncedAt
        );
    }

    public static List<IngredientResponse> ToResponse(this List<Ingredient> ingredients)
    {
        return ingredients.Select(x => x.ToResponse()).ToList();
    }
    
    
}