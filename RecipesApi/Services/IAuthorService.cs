using RecipesApi.Models.Dtos;
using RecipesApi.Models.Entities;
using RecipesApi.Models.Response;

namespace RecipesApi.Services
{
    public interface IAuthorService
    {
        Task<IEnumerable<AuthorResponse>> GetAllAsync(string? searchQuery);
        Task<PagedResult<AuthorResponse>> GetAllPaginatedAsync(
            string? searchQuery,
            string sortDirection = "asc",
            int pageNumber = 1,
            int pageSize = 10
        );
        Task<AuthorResponse?> GetByIdAsync(Guid id);
        Task<AuthorResponse> AddAsync(CreateAuthorDto author, IFormFile image);
        Task<bool> UpdateAsync(Guid id, UpdateAuthorDto author, IFormFile? image);
        Task<bool> DeleteAsync(Guid id);
    }
}
