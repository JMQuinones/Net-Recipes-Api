using RecipesApi.Models.Entities;

namespace RecipesApi.Models.Response
{
    public class AuthorResponse
    {
        public required string Name { get; set; }
        public required string About { get; set; }
        public string? PhotoUrl { get; set; }
        public virtual List<RecipeResponse>? Recipes { get; set; }
    }
}
