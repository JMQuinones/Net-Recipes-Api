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
        public async Task<IEnumerable<RecipeResponse>> GetAllAsync()
        {
            return await this._recipeService.GetAllAsync();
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

        
    }
}
