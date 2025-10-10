using RecipesApi.Models.Entities;
using RecipesApi.Models.Response;

namespace RecipesApi.Utilities
{
    public static class Mappers
    {
        public static RecipeResponse MapRecipeToDto(Recipe r)
        {
            return new RecipeResponse
            {
                Id = r.Id,
                Title = r.Title,
                Description = r.Description,
                Ingredients = r.Ingredients,
                IsApproved = r.IsApproved,
                PrepTime = r.PrepTime,
                SkillLevel = r.SkillLevel.ToString() ?? "",
                AuthorName = r.Author.Name,
                AuthorId = r.Author.Id,
                ImageUrls = r.Images?.Select(i => i.Url is null ? "" : i.Url).ToList() ?? new List<string>()
            };
        }

        public static AuthorResponse MapAuthorToDto(Author a)
        {
            List<RecipeResponse> recipes = new List<RecipeResponse>();
            if (a.Recipes is not null)
            {
                foreach (var recipe in a.Recipes)
                {
                    recipes.Add(MapRecipeToDto(recipe));
                }
            }

            return new AuthorResponse
            {
                Id = a.Id,
                Name = a.Name,
                About = a.About,
                PhotoUrl = a.PhotoUrl,
                Recipes = recipes
            };
        }
    }
}
