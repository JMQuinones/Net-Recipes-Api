using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;
using RecipesApi.Data;
using RecipesApi.Models.Dtos;
using RecipesApi.Models.Entities;

namespace RecipesApi.Services
{
    public class RecipeService : IRecipeService
    {
        private const string UploadDirectory = "Recipes";
        private readonly List<string> _allowedExtensions = [".jpg", ".jpeg", ".png"];
        private readonly RecipesContext _context;
        private readonly IFileStorageService _fileStorageService;
        public RecipeService(RecipesContext context, IFileStorageService fileStorageService)
        {
            _context = context;
            _fileStorageService = fileStorageService;
        }

        public async Task<IEnumerable<Recipe>> GetAllAsync()
        {
            return await _context.Recipes.Include(a => a.Author).ToListAsync();
        }

        public async Task<List<string>> CreateRecipeAsync(CreateRecipeDto recipe, List<IFormFile> images)
        {
            // TODO Save the recipe

            if (images == null || images.Count == 0)
                throw new BadHttpRequestException("At least one image is required");

            var uploadedFiles = new List<string>();

            foreach (var image in images)
            {
                if (_allowedExtensions.Contains(Path.GetExtension(image.FileName)))
                {
                    uploadedFiles.Add(await _fileStorageService.SaveFileAsync(image, UploadDirectory));

                }
            }

            return uploadedFiles;
        }

        /*private async Task<long> SaveFileAsync(FileMultipartSection fileSection, List<string> filePaths, List<string> notUploadedFiles)
        {
            var extension = Path.GetExtension(fileSection.FileName);
            if (!_allowedExtensions.Contains(extension))
            {
                notUploadedFiles.Add(fileSection.FileName);
                return 0;
            }
            Directory.CreateDirectory(UploadDirectory);
            var filePath = Path.Combine(UploadDirectory, fileSection.FileName);
            await using var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, 1024);
            await fileSection.FileStream.CopyToAsync(stream);
            filePaths.Add(GetFullFilePath(fileSection));
            return fileSection.FileStream.Length;
        }

        private string GetFullFilePath(FileMultipartSection fileSection)
        {
            return !string.IsNullOrEmpty(fileSection.FileName)
                ? Path.Combine(Directory.GetCurrentDirectory(), UploadDirectory, fileSection.FileName)
                : string.Empty;
        }*/


    }
}
