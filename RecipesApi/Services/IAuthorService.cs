using RecipesApi.Models.Dtos;
using RecipesApi.Models.Entities;

namespace RecipesApi.Services
{
    public interface IAuthorService
    {
        Task<IEnumerable<Author>> GetAllAsync();
        Task<Author?> GetByIdAsync(Guid id);
        Task<Author> AddAsync(CreateAuthorDto author, IFormFile image);
        Task<bool> UpdateAsync(Guid id, UpdateAuthorDto author, IFormFile? image);
        Task<bool> DeleteAsync(Guid id);
    }
}
