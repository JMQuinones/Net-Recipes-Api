using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;
using RecipesApi.Data;
using RecipesApi.Models.Dtos;
using RecipesApi.Models.Entities;
using RecipesApi.Models.Response;
using RecipesApi.Utilities;

namespace RecipesApi.Services
{
    public class RecipeService : IRecipeService
    {
        private const string UploadDirectory = "Recipes";
        private readonly List<string> _allowedExtensions = [".jpg", ".jpeg", ".png"];
        private readonly RecipesContext _context;
        private readonly IFileStorageService _fileStorageService;
        private readonly IAuthorService _authorService;
        public RecipeService(RecipesContext context, IFileStorageService fileStorageService, IAuthorService authorService)
        {
            _context = context;
            _fileStorageService = fileStorageService;
            _authorService = authorService;
        }

        public async Task<IEnumerable<RecipeResponse>> GetAllAsync()
        {
            return await _context.Recipes
                .Include(r => r.Author)
                .Include(r => r.Images)
                .Select(r => Mappers.MapRecipeToDto(r))
                .ToListAsync();
        }


        public async Task<RecipeResponse?> GetByIdAsync(Guid id)
        {
            var recipe = await _context.Recipes
                .Include(r => r.Images)
                .Include(r => r.Author)
                .FirstOrDefaultAsync(x => x.Id == id);

            return recipe is not null ? Mappers.MapRecipeToDto(recipe) : null;
        }

        public async Task<RecipeResponse> CreateRecipeAsync(CreateRecipeDto recipe, List<IFormFile> images)
        {
            if (images == null || images.Count == 0)
                throw new BadHttpRequestException("At least one image is required");

            Author? author = await _context.Authors.FindAsync(recipe.AuthorId);
            if (author == null)
                throw new BadHttpRequestException("Author not found");

            Recipe newRecipe = new()
            {
                //Id = new Guid(),
                Title = recipe.Title,
                Description = recipe.Description,
                Ingredients = recipe.Ingredients,
                PrepTime = recipe.PrepTime,
                Type = recipe.Type,
                SkillLevel = recipe.SkillLevel,
                AuthorId = recipe.AuthorId,
                Author = author,
                Servigs = recipe.Servigs,
            };
            _context.Recipes.Add(newRecipe);

            //var uploadedFiles = new List<string>();

            foreach (var image in images)
            {
                if (_allowedExtensions.Contains(Path.GetExtension(image.FileName)))
                {
                    var url = await _fileStorageService.SaveFileAsync(image, UploadDirectory);
                    RecipeImage imageRecipe = new()
                    {
                        Url = url,
                        RecipeId = newRecipe.Id
                    };
                    _context.RecipeImages.Add(imageRecipe);
                    //uploadedFiles.Add(await _fileStorageService.SaveFileAsync(image, UploadDirectory));
                }
            }
            /*foreach (var file in uploadedFiles)
            {
                RecipeImage imageRecipe = new()
                {
                    Url = file
                };
                _context.RecipeImages.Add(imageRecipe);
            }*/
            await _context.SaveChangesAsync();
            return Mappers.MapRecipeToDto(newRecipe);
        }

        public async Task<bool> ApproveRecipeAsync(Guid id)
        {
            var recipe = await _context.Recipes.FindAsync(id) ?? throw new BadHttpRequestException("Recipe not found");
            recipe.IsApproved = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public Task<bool> UpdateAsync(Guid id, UpdateRecipeDto recipe, IFormFile? image)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        /*private static RecipeResponse MapToDto(Recipe r)
        {
            return new RecipeResponse
            {
                Id = r.Id,
                Title = r.Title,
                Description = r.Description,
                Ingredients = r.Ingredients,
                IsApproved = r.IsApproved,
                PrepTime = r.PrepTime,
                AuthorName = r.Author.Name,
                AuthorId = r.Author.Id,
                ImageUrls = r.Images.Select(i => i.Url!).ToList()
            };
        }*/
    }
}
