using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using RecipesApi.Models.Dtos;
using RecipesApi.Models.Entities;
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
        public async Task<IEnumerable<Recipe>> GetAllAsync()
        {
            return await this._recipeService.GetAllAsync();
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

            await _recipeService.CreateRecipeAsync(request, images);
            //var result = await _service.UploadFilesAsync(Request.Body, Request.ContentType!);
            return Ok();
        }

        
    }
}
