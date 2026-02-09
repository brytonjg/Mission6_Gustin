using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission6_Assignment.Models;

public class Movie
{
    [Key]
    public int MovieID { get; set; }
    [Required]
    public string Category { get; set; }    
    [Required]
    public string Title { get; set; }
    [Required]
    public int Year { get; set; }
    [Required]
    public string Director { get; set; }
    [Required]
    public int RatingID { get; set; } // FK to rating table
    public Rating? Rating { get; set; } //Navigation Property
    public bool Edited { get; set; }
    public string? LentTo { get; set; }
    // Notes field that's limited to 25 characters
    [StringLength(25)]
    public string? Notes { get; set; }

}