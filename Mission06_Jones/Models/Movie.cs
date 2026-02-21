using System.ComponentModel.DataAnnotations;

namespace Mission06_Jones.Models;

public class Movie
{
    public int MovieId { get; set; }       
    public int? CategoryId { get; set; }

    [Required]
    public string Title { get; set; } = "";

    [Required]
    [Range(1888, 2100)]
    public int Year { get; set; }

    public string? Director { get; set; }
    public string? Rating { get; set; }

    [Required]
    public bool Edited { get; set; }

    public string? LentTo { get; set; }

    [Required]
    public bool CopiedToPlex { get; set; }

    public string? Notes { get; set; }
}