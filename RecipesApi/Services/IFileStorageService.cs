namespace RecipesApi.Services
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(IFormFile file, string folder = "Common");
        bool DeleteFile(string filePath);
    }
}
