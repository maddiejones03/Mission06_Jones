using System.ComponentModel.DataAnnotations;

namespace Mission06_Jones.Models;

public class Category
{
    public int CategoryId { get; set; }
    
    [Required]
    [StringLength(50)]
    public string CategoryName { get; set; } = "";
    
    public ICollection<Movie>? Movies { get; set; }
}