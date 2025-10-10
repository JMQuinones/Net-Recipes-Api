using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using RecipesApi.Models.Dtos;
using RecipesApi.Models.Entities;
using RecipesApi.Models.Response;
using RecipesApi.Services;
using RecipesApi.Utilities;

namespace RecipesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipesController : ControllerBase
    {
        private readonly IRecipeService _recipeService;
        public RecipesController(IRecipeService recipeService)
        {
            _recipeService = recipeService;
        }

        [HttpGet]
        public async Task<IEnumerable<RecipeResponse>> GetAllAsync([FromQuery] string? searchQuery)
        {
            Console.WriteLine($"Query: {searchQuery}");
            return await this._recipeService.GetAllAsync(searchQuery);
        }   

        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<RecipeResponse>>> GetAllPaginated(
        [FromQuery] string? searchQuery,
        [FromQuery] string? sortBy = "title",
        [FromQuery] string sortDirection = "asc",
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
        {
            if (pageNumber <= 0 || pageSize <= 0)
                return BadRequest("Page number and size must be greater than 0.");

            var result = await _recipeService.GetAllPaginatedAsync(
                searchQuery, sortBy, sortDirection, pageNumber, pageSize);

            return Ok(result);
        }

        [HttpGet("{id:Guid}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var author = await this._recipeService.GetByIdAsync(id);
            return author is not null ? Ok(author) : NotFound();
        }



        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SaveRecipe(
            [FromForm] CreateRecipeDto request,
            [FromForm] List<IFormFile> images
        )
        {
            if (images == null || images.Count == 0)
                return BadRequest("At least one image is required.");

            var result = await _recipeService.CreateRecipeAsync(request, images);
            return Ok(result);
        }

        [HttpPut("{id:Guid}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateRecipeAsync(
            [FromForm] UpdateRecipeDto request,
            [FromForm] List<IFormFile>? images,
            Guid id
        )
        {
            if (await _recipeService.UpdateAsync(id, request, images))
            {
                return Ok();
            }
            return BadRequest();
        }

        [HttpDelete("{id:Guid}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            if (await _recipeService.DeleteAsync(id))
            {
                return Ok();
            }
            return BadRequest();
        }
    }
}
