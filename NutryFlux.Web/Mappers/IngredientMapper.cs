using NutryFlux.Service.Interface;
using NutryFlux.Service.Interface.ForApiClient;
using NutryFlux.Web.Extensions;
using NutryFlux.Web.Request;
using NutryFlux.Web.Response;

namespace NutryFlux.Web.Mappers;

public class IngredientMapper
{
    private readonly IIngredientService _ingredientService;

    public IngredientMapper(IIngredientService ingredientService)
    {
        _ingredientService = ingredientService;
    }

    public async Task<List<IngredientResponse>> GetAllAsync()
    {
        var result = await _ingredientService.GetAllAsync();
        return result.ToResponse();
    }

    public async Task<IngredientResponse?> GetByIdAsync(Guid id)
    {
        var result = await _ingredientService.GetByIdAsync(id);
        return result?.ToResponse();
    }

    public async Task<IngredientResponse> InsertAsync(IngredientRequest request)
    {
        var result = await _ingredientService.InsertAsync(
            request.Name,
            request.CaloriesPer100,
            request.ProteinPer100,
            request.FatPer100,
            request.CarbsPer100,
            request.ExternalId);

        return result.ToResponse();
    }

    public async Task<IngredientResponse> UpdateAsync(Guid id, IngredientRequest request)
    {
        var result = await _ingredientService.UpdateAsync(
            id,
            request.Name,
            request.CaloriesPer100,
            request.ProteinPer100,
            request.FatPer100,
            request.CarbsPer100);

        return result.ToResponse();
    }

    public async Task<IngredientResponse> DeleteAsync(Guid id)
    {
        var result = await _ingredientService.DeleteByIdAsync(id);
        return result.ToResponse();
    }


}