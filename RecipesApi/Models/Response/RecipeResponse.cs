namespace RecipesApi.Models.Response
{
    public class RecipeResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Ingredients { get; set; } = null!;
        public bool IsApproved { get; set; }
        public string? PrepTime { get; set; }
        public string? AuthorName { get; set; }
        public string? SkillLevel { get; set; }
        public Guid AuthorId { get; set; }
        public List<string>? ImageUrls { get; set; }
    }
}
