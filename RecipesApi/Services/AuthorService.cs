using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RecipesApi.Data;
using RecipesApi.Models.Dtos;
using RecipesApi.Models.Entities;
using RecipesApi.Models.Response;
using RecipesApi.Utilities;

namespace RecipesApi.Services
{
    public class AuthorService : IAuthorService
    {

        private readonly IFileStorageService _fileStorageService;
        private readonly RecipesContext _context;
        const string folder = "Author";

        public AuthorService(RecipesContext context, IFileStorageService fileStorageService)
        {
            _context = context;
            _fileStorageService = fileStorageService;
        }

        public async Task<IEnumerable<AuthorResponse>> GetAllAsync()
        {
            return await _context.Authors
                .Include(a => a.Recipes)
                .Select(a => Mappers.MapAuthorToDto(a))
                .ToListAsync();
        }


        public async Task<AuthorResponse?> GetByIdAsync(Guid id)
        {
            var author = await _context.Authors.Include(a => a.Recipes).FirstOrDefaultAsync(x => x.Id == id);
            return author is not null ? Mappers.MapAuthorToDto(author) : null;
        }
        public async Task<AuthorResponse> AddAsync(CreateAuthorDto author, IFormFile image)
        {
            // TODO: Upload to cloud storage
            var filePath = await _fileStorageService.SaveFileAsync(image, folder);

            Author newAuthor = new()
            {
                Name = author.Name,
                About = author.About,
                PhotoUrl = filePath
            };
            _context.Authors.Add(newAuthor);
            AuthorResponse res = Mappers.MapAuthorToDto(newAuthor);
            await _context.SaveChangesAsync();
            return res;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author is not null)
            {
                author.DeletetAt = DateTime.UtcNow;
                //_context.Authors.Update(author);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> UpdateAsync(Guid id, UpdateAuthorDto author, IFormFile? image)
        {
            var existingAuthor = await _context.Authors.FindAsync(id);

            if (existingAuthor is not null)
            {
                if (image is not null)
                {
                    // TODO Delete previous image
                    _fileStorageService.DeleteFile(existingAuthor.PhotoUrl);
                    var newImagePath = await _fileStorageService.SaveFileAsync(image, folder);
                    existingAuthor.PhotoUrl = newImagePath;
                }
                existingAuthor.Name = !author.Name.IsNullOrEmpty() ? author.Name! : existingAuthor.Name;
                existingAuthor.About = !author.About.IsNullOrEmpty() ? author.About! : existingAuthor.About;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;

        }
    }
}
