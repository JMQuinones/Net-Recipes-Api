using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecipesApi.Models.Entities
{
    public enum Type
    {
        Breakfast,
        Main,
        Dinner,
        Dessert
    }
    public enum SkillLevel
    {
        Beginner,
        Intermidiate,
        Expert
            
    }
    public class Recipe: BaseEntity
    {
        [Required]
        public required string Title { get; set; }
        [Required]
        public required string Description { get; set; }
        [Required]
        public required string Ingredients { get; set; }
        public bool IsApproved { get; set; } = false;
        public int? Servigs { get; set; }
        public string? PrepTime { get; set; }
        public Type Type { get; set; }
        public SkillLevel SkillLevel { get; set; }
        public Guid AuthorId { get; set; }
        [ForeignKey("AuthorId")]
        public Author Author { get; set; }
        public virtual ICollection<RecipeImage> Images { get; set; }
    }
}
