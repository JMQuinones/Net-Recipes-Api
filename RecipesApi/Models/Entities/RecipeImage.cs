using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecipesApi.Models.Entities
{
    public class RecipeImage : BaseEntity
    {       
        public string? Url { get; set; }
        public Guid RecipeId { get; set; }
        [ForeignKey("RecipeId")]
        public Recipe Recipe { get; set; }
        //public virtual ICollection<Recipe> Recipes { get; set; }      
    }
}
