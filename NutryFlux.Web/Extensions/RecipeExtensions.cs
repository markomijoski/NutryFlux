using NutryFlux.Domain.Models;
using NutryFlux.Web.Response;

namespace NutryFlux.Web.Extensions;

public static class RecipeExtensions
{
    public static RecipeResponse ToResponse(this Recipe recipe)
    {
        var ingredients = recipe.RecipeIngredients
            .Select(ri => new RecipeIngredientResponse(
                ri.IngredientId,
                ri.Ingredient.Name,
                ri.Quantity,
                ri.Unit))
            .ToList();

        var totalCalories = recipe.RecipeIngredients
            .Sum(ri => (ri.Ingredient.CaloriesPer100 / 100) * ri.Quantity);

        return new RecipeResponse(
            recipe.Id,
            recipe.Name,
            recipe.Description,
            recipe.PreparationTimeMinutes,
            recipe.Instructions,
            ingredients,
            totalCalories
        );
    }

    public static List<RecipeResponse> ToResponse(this List<Recipe> recipes)
    {
        return recipes.Select(x => x.ToResponse()).ToList();
    }
}