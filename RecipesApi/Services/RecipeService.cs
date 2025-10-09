using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.IdentityModel.Tokens;
using RecipesApi.Data;
using RecipesApi.Models.Dtos;
using RecipesApi.Models.Entities;
using RecipesApi.Models.Response;
using RecipesApi.Utilities;
using static NuGet.Packaging.PackagingConstants;
using static System.Net.Mime.MediaTypeNames;

namespace RecipesApi.Services
{
    public class RecipeService : IRecipeService
    {
        //private const string UploadDirectory = "Recipes";
        // Todo create file validator
        // private readonly List<string> _allowedExtensions = [".jpg", ".jpeg", ".png"];
        private readonly RecipesContext _context;
        private readonly IFileStorageService _fileStorageService;
        public RecipeService(RecipesContext context, IFileStorageService fileStorageService, IAuthorService authorService)
        {
            _context = context;
            _fileStorageService = fileStorageService;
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
            List<string> _allowedExtensions = [".jpg", ".jpeg", ".png"];
            if (images == null || images.Count == 0)
                throw new BadHttpRequestException("At least one image is required");

            Author? author = await _context.Authors.FindAsync(recipe.AuthorId);
            if (author == null)
                throw new BadHttpRequestException("Author not found");



            var uploadedFiles = new List<string>();

            using IDbContextTransaction transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                Recipe newRecipe = new()
                {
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
                await _context.SaveChangesAsync();

                foreach (var image in images)
                {
                    if (_allowedExtensions.Contains(Path.GetExtension(image.FileName).ToLowerInvariant()))
                    {
                        var url = await _fileStorageService.SaveFileAsync(image, newRecipe.Id.ToString(), "Recipes");
                        uploadedFiles.Add(url);

                        RecipeImage imageRecipe = new()
                        {
                            Url = url,
                            RecipeId = newRecipe.Id
                        };

                        _context.RecipeImages.Add(imageRecipe);
                        //uploadedFiles.Add(await _fileStorageService.SaveFileAsync(image, UploadDirectory));
                    }
                }
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Mappers.MapRecipeToDto(newRecipe);
            }
            catch (Exception e)
            {
                await transaction.RollbackAsync();

                foreach (var url in uploadedFiles)
                {

                    await _fileStorageService.DeleteFileAsync(url);
                }
                throw new Exception("Failed to create recipe with images", e);
            }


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

        public async Task<bool> UpdateAsync(Guid id, UpdateRecipeDto recipe, List<IFormFile>? images)
        {

            using var transaction = await _context.Database.BeginTransactionAsync();
            List<string> uploadedFiles = new List<string>();
            try
            {
                Recipe? existingRecipe = await _context.Recipes
                 .Include(r => r.Images)
                 .FirstOrDefaultAsync(x => x.Id == id);

                if (recipe.AuthorId is not null)
                {
                    Author? existingAuthor = await _context.Authors.FindAsync(recipe.AuthorId) ??
                        throw new BadHttpRequestException("Author not found");

                }
                if (existingRecipe is not null)
                {
                    if (!images.IsNullOrEmpty())
                    {
                        foreach (RecipeImage existingImage in existingRecipe.Images)
                        {
                            await _fileStorageService.DeleteFileAsync(existingImage.Url!);

                        }
                        foreach (IFormFile newImage in images)
                        {
                            var url = await _fileStorageService.SaveFileAsync(newImage, id.ToString(), "Recipes");
                            uploadedFiles.Add(url);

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
                    await transaction.CommitAsync();

                    return true;
                }
                return false;


            }
            catch (Exception e)
            {
                await transaction.RollbackAsync();
                foreach (var file in uploadedFiles)
                {
                    await _fileStorageService.DeleteFileAsync(file);
                }

                throw new Exception("Failed to update recipe", e);
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            Recipe? existingRecipe = await _context.Recipes.FindAsync(id);
            if (existingRecipe is not null)
            {
                existingRecipe.DeletetAt = DateTime.UtcNow;
                existingRecipe.IsApproved = false;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
