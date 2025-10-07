using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RecipesApi.Data;
using RecipesApi.Models.Dtos;
using RecipesApi.Models.Entities;
using RecipesApi.Models.Response;
using RecipesApi.Utilities;
using static System.Net.Mime.MediaTypeNames;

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
            RecipeResponse res = Mappers.MapRecipeToDto(newRecipe);
            await _context.SaveChangesAsync();
            return res;
        }

        public async Task<bool> ApproveRecipeAsync(Guid id)
        {
            var recipe = await _context.Recipes.FindAsync(id);
            if (recipe is null)
                return false;
            recipe.IsApproved = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(Guid id, UpdateRecipeDto recipe, List<IFormFile> images)
        {
            var existingRecipe = await _context.Recipes
                .Include(r => r.Images)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (existingRecipe is null)
                return false;
            if (!images.IsNullOrEmpty() /*&& !existingRecipe.Images.IsNullOrEmpty()*/)
            {
                /* TODO Delete existing images
                foreach (RecipeImage existingImage in existingRecipe.Images)
                {
                    _fileStorageService.DeleteFile(existingImage.Url!);

                }*/
                foreach (IFormFile newImage in images)
                {
                    var url = await _fileStorageService.SaveFileAsync(newImage, UploadDirectory);
                    RecipeImage imageRecipe = new()
                    {
                        Url = url,
                        RecipeId = id
                    };
                    _context.RecipeImages.Add(imageRecipe);
                }

            }
            existingRecipe.Title = recipe.Title.IsNullOrEmpty() ? existingRecipe.Title : recipe.Title!;
            existingRecipe.Description = recipe.Description.IsNullOrEmpty() ? existingRecipe.Description : recipe.Description!;
            existingRecipe.Ingredients = recipe.Ingredients.IsNullOrEmpty() ? existingRecipe.Ingredients : recipe.Title!;
            existingRecipe.Servigs = recipe.Servigs is null ? existingRecipe.Servigs : recipe.Servigs!;
            existingRecipe.PrepTime = recipe.PrepTime.IsNullOrEmpty() ? existingRecipe.PrepTime : recipe.PrepTime!;
            existingRecipe.AuthorId = (Guid)(recipe.AuthorId is null ? existingRecipe.AuthorId : recipe.AuthorId!);
            existingRecipe.SkillLevel = (SkillLevel)(recipe.SkillLevel is null ? existingRecipe.SkillLevel : recipe.SkillLevel);
            existingRecipe.Type = (Models.Entities.Type)(recipe.Type is null ? existingRecipe.Type : recipe.Type!);

            await _context.SaveChangesAsync();
            return true;


        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            Recipe? existingRecipe = await _context.Recipes.FindAsync(id);
            if (existingRecipe is not null) { 
                existingRecipe.DeletetAt = DateTime.UtcNow;
                existingRecipe.IsApproved = false;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
