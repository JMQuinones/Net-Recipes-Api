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

        public async Task<IEnumerable<AuthorResponse>> GetAllAsync(string? searchQuery)
        {
            IQueryable<Author> query = GetBaseQuery(searchQuery);
            var recipes = await query.ToListAsync();
            return recipes.Select(a => Mappers.MapAuthorToDto(a));
        }

        public async Task<PagedResult<AuthorResponse>> GetAllPaginatedAsync(string? searchQuery, string sortDirection = "asc", int pageNumber = 1, int pageSize = 10)
        {
            IQueryable<Author> query = GetBaseQuery(searchQuery);

            query = sortDirection.ToLower() switch
            {
                ("desc") => query.OrderByDescending(a => a.Name),
                _ => query.OrderBy(a => a.Name)
            };

            var pagedRecipes = await query.ToPagedResultAsync(pageNumber, pageSize);

            var mapped = pagedRecipes.Items.Select(Mappers.MapAuthorToDto);

            // ✅ Return full paged result with mapped data
            return new PagedResult<AuthorResponse>
            {
                Items = mapped,
                TotalCount = pagedRecipes.TotalCount,
                PageNumber = pagedRecipes.PageNumber,
                PageSize = pagedRecipes.PageSize
            };
        }

        private IQueryable<Author> GetBaseQuery(string? searchQuery)
        {
            IQueryable<Author> query = _context.Authors
                            .Include(a => a.Recipes)
                            .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                searchQuery = searchQuery.ToLower();
                query = query.Where(a => a.Name.ToLower().Contains(searchQuery));
            }
            return query;
        }


        public async Task<AuthorResponse?> GetByIdAsync(Guid id)
        {
            var author = await _context.Authors.Include(a => a.Recipes).FirstOrDefaultAsync(x => x.Id == id);
            return author is not null ? Mappers.MapAuthorToDto(author) : null;
        }
        public async Task<AuthorResponse> AddAsync(CreateAuthorDto author, IFormFile image)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            string filePath = string.Empty;
            try
            {
                Author newAuthor = new()
                {
                    Name = author.Name,
                    About = author.About,
                };

                // TODO: Upload to cloud storage
                _context.Authors.Add(newAuthor);
                await _context.SaveChangesAsync();

                filePath = await _fileStorageService.SaveFileAsync(image, newAuthor.Id.ToString(), folder);

                newAuthor.PhotoUrl = filePath;
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return Mappers.MapAuthorToDto(newAuthor); ;
            }
            catch (Exception e)
            {
                await transaction.RollbackAsync();
                await _fileStorageService.DeleteFileAsync(filePath);
                
                throw new Exception("Failed to create author with image", e);
            }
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

            using var transaction = await _context.Database.BeginTransactionAsync();
            string filePath = string.Empty;
            try
            {
                var existingAuthor = await _context.Authors.FindAsync(id);

                if (existingAuthor is not null)
                {
                    if (image is not null)
                    {
                        await _fileStorageService.DeleteFileAsync(existingAuthor.PhotoUrl??"");
                        filePath = await _fileStorageService.SaveFileAsync(image, id.ToString(), folder);
                        existingAuthor.PhotoUrl = filePath;
                    }
                    existingAuthor.Name = !author.Name.IsNullOrEmpty() ? author.Name! : existingAuthor.Name;
                    existingAuthor.About = !author.About.IsNullOrEmpty() ? author.About! : existingAuthor.About;
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return true;
                }
                return false;
            }
            catch (Exception e)
            {
                await transaction.RollbackAsync();
                await _fileStorageService.DeleteFileAsync(filePath??"");
                Console.WriteLine($"Failed to update author with image {e.Message}");
                throw new Exception("Failed to update author with image", e);
            }
            

        }

        
    }
}
