using Microsoft.EntityFrameworkCore;
using RecipesApi.Models.Entities;
using System.Reflection.Metadata;
using static System.Net.Mime.MediaTypeNames;

namespace RecipesApi.Data
{
    public class RecipesContext : DbContext
    {
        public RecipesContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Author> Authors{ get; set; }
        public DbSet<RecipeImage> RecipeImages { get; set; }

        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Recipe>()
                .HasQueryFilter(r => r.DeletetAt == null)
                .Property(b => b.IsApproved)
                .HasDefaultValue(false);

            /* TODO: Handle author and "deletion"
            modelBuilder.Entity<Author>()
                .HasQueryFilter(a => a.DeletetAt == null);*/

            modelBuilder.Entity<RecipeImage>()
                .HasQueryFilter(a => a.DeletetAt == null);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is BaseEntity &&
                            (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                var entity = (BaseEntity)entry.Entity;

                if (entry.State == EntityState.Added)
                {
                    entity.CreatedAt = DateTime.UtcNow;
                }

                entity.UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
