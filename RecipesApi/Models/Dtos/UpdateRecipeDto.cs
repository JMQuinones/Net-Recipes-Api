using RecipesApi.Models.Entities;

namespace RecipesApi.Models.Dtos
{
    public class UpdateRecipeDto
    {
        public required string? Title { get; set; }
        public required string? Description { get; set; }
        public required string? Ingredients { get; set; }
        public int? Servigs { get; set; }
        public string? PrepTime { get; set; }
        public Entities.Type? Type { get; set; }
        public SkillLevel? SkillLevel { get; set; }
        public Guid? AuthorId { get; set; }
    }
}