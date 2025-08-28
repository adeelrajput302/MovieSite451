using Microsoft.EntityFrameworkCore;
using MovieSite.Models;

namespace MovieSite.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Ad> Ads { get; set; }
        public DbSet<Redirect> Redirects { get; set; }

        // OnModelCreating should be inside the class
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Action" },
                new Category { Id = 2, Name = "Comedy" },
                new Category { Id = 3, Name = "Drama" }
                // add more categories as needed
            );

            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Thriller" },
                new Genre { Id = 2, Name = "Romance" },
                new Genre { Id = 3, Name = "Sci-Fi" }
                // add more genres as needed
            );
        }
    }
}
