using RecipesApi.Models.Dtos;
using RecipesApi.Models.Entities;
using RecipesApi.Models.Response;

namespace RecipesApi.Services
{
    public interface IAuthorService
    {
        Task<IEnumerable<AuthorResponse>> GetAllAsync();
        Task<AuthorResponse?> GetByIdAsync(Guid id);
        Task<AuthorResponse> AddAsync(CreateAuthorDto author, IFormFile image);
        Task<bool> UpdateAsync(Guid id, UpdateAuthorDto author, IFormFile? image);
        Task<bool> DeleteAsync(Guid id);
    }
}
