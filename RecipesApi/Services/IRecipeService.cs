using RecipesApi.Models.Dtos;
using RecipesApi.Models.Entities;
using Microsoft.AspNetCore.Http;
using RecipesApi.Models.Response;

namespace RecipesApi.Services
{
    public interface IRecipeService
    {
        Task<IEnumerable<RecipeResponse>> GetAllAsync();
        Task<RecipeResponse> CreateRecipeAsync(CreateRecipeDto recipe, List<IFormFile> images);
        Task<RecipeResponse?> GetByIdAsync(Guid id);
        Task<bool> ApproveRecipeAsync(Guid id);
        Task<bool> UpdateAsync(Guid id, UpdateRecipeDto recipe, List<IFormFile>? images);
        Task<bool> DeleteAsync(Guid id);
    }
}