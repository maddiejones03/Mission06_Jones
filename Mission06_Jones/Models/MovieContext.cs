using Microsoft.EntityFrameworkCore;

namespace Mission06_Jones.Models;

// This class represents the database context for the Movie application.
// It inherits from DbContext, which is the primary class for interacting with a database in Entity Framework Core.
public class MovieContext : DbContext
{
    // Constructor that passes DbContext options to the base class.
    // The options include the database provider (e.g., SQL Server, SQLite) and connection string.
    public MovieContext(DbContextOptions<MovieContext> options) : base(options)
    {
    }

    // DbSet represents a collection of entities in the database.
    // Each DbSet corresponds to a table in the database.
    public DbSet<Movie> Movies { get; set; } // Represents the Movies table

    public DbSet<Category>
        Categories { get; set; } // Represents the Categories table (make sure this is added if missing)

    // This method is used to configure the model and database schema.
    // It is called by Entity Framework when the model is being created.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Specify the table names in the database.
        // This is optional but helps ensure the table names match your desired naming convention.
        modelBuilder.Entity<Movie>().ToTable("Movies"); // Maps the Movie entity to the "Movies" table
        modelBuilder.Entity<Category>().ToTable("Categories"); // Maps the Category entity to the "Categories" table
    }
}