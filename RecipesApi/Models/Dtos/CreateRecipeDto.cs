using RecipesApi.Models.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecipesApi.Models.Dtos
{
    public class CreateRecipeDto
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required string Ingredients { get; set; }
        public int? Servigs { get; set; }
        public string? PrepTime { get; set; }
        public Entities.Type Type { get; set; }
        public SkillLevel SkillLevel { get; set; }
        public Guid AuthorId { get; set; }
    }
}
