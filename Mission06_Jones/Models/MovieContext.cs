using Microsoft.EntityFrameworkCore;

namespace Mission06_Jones.Models;

public class MovieContext : DbContext
{
    public MovieContext(DbContextOptions options) : base(options)
    {
        
    }
    public DbSet<Movie> Movies { get; set; }
}
