using Microsoft.EntityFrameworkCore;

namespace Mission6_Assignment.Models;

public class MovieCollectionContext : DbContext
{
    public MovieCollectionContext(DbContextOptions<MovieCollectionContext> options) : base(options)
    {
        
    }
    
    public DbSet<Rating>  Ratings { get; set; } //Ratings table
    public DbSet<Movie> Movies { get; set; }  //Movies table

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Rating>().HasData(
            new Rating { RatingId = 1, RatingName = "G" },
            new Rating { RatingId = 2, RatingName = "PG" },
            new Rating { RatingId = 3, RatingName = "PG-13" },
            new Rating { RatingId = 4, RatingName = "R" }
        );
    }
}