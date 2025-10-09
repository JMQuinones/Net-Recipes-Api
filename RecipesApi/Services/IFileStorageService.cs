namespace RecipesApi.Services
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(IFormFile file, string entityId, string entityType = "Common" );
        bool DeleteFile(string filePath);
        Task DeleteFileAsync(string? filePath);
    }
}
