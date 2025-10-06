using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipesApi.Models.Dtos;
using RecipesApi.Models.Entities;
using RecipesApi.Models.Response;
using RecipesApi.Services;

namespace RecipesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorService _authorService;
        public AuthorController(IAuthorService authorService)
        {
            _authorService = authorService;
        }
        [HttpGet]
        public async Task<IEnumerable<AuthorResponse>> GetAllAsync()
        {
            return await _authorService.GetAllAsync();
        }
        [HttpGet("{id:Guid}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var author = await _authorService.GetByIdAsync(id);
            return author is null ? NotFound() : Ok(author);
        }
        
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SaveRecipeAsync(
            [FromForm] CreateAuthorDto request,
            [FromForm] IFormFile image
        )
        {
            if (image == null)
                return BadRequest("At least one image is required.");

            var author = await _authorService.AddAsync(request, image);
            
            return Ok(author);
        }

        [HttpPut("{id:Guid}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateRecipeAsync(
            [FromForm] UpdateAuthorDto request,
            [FromForm] IFormFile? image,
            Guid id
        )
        {
            if (await _authorService.UpdateAsync(id, request, image))
            {
                return Ok();
            }
            return BadRequest();
        }

        [HttpDelete("{id:Guid}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            if (await _authorService.DeleteAsync(id))
            {
                return Ok();
            }
            return BadRequest();
        }
    }
}
