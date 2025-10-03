using RecipesApi.Models.Dtos;
using RecipesApi.Models.Entities;
using Microsoft.AspNetCore.Http;

namespace RecipesApi.Services
{
    public interface IRecipeService
    {
        Task<IEnumerable<Recipe>> GetAllAsync();
        Task<List<string>> CreateRecipeAsync(CreateRecipeDto recipe, List<IFormFile> images);
    }
}