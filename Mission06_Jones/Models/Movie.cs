using System.ComponentModel.DataAnnotations;

namespace Mission06_Jones.Models;

public class Movie
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Category { get; set; } = string.Empty;

    [Required]
    [Range(1880, 2030)]
    public int Year { get; set; }

    [Required]
    public string Director { get; set; } = string.Empty;

    [Required]
    public string Rating { get; set; } = string.Empty;

    public bool Edited { get; set; }  
    
    public string? LentTo { get; set; }

    [StringLength(25)]
    public string? Notes { get; set; }  
}