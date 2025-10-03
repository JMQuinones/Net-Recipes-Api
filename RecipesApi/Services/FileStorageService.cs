
using System.IO;

namespace RecipesApi.Services
{
    public class FileStorageService : IFileStorageService
    {
        const string RootFolder = "FilesUploaded";

        public bool DeleteFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }
            return false;
        }

        public async Task<string> SaveFileAsync(IFormFile file, string folder = "Common")
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty", nameof(file));

            var filePath = Path.Combine([RootFolder, folder]);

            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            filePath = Path.Combine(filePath, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
                // TODO Save file path to DB
            }
            return filePath;
        }

        
    }
}
