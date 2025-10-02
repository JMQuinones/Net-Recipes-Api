using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecipesApi.Models.Entities
{
    public class Author: BaseEntity
    {

        [Required]
        public required string Name { get; set; }
        [Required]
        public required string About { get; set; }
        public string? PhotoUrl { get; set; }

        public virtual ICollection<Recipe> Recipes { get; set; }

    }
}
