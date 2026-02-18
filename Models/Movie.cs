using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission6_Assignment.Models;

public class Movie
{
    [Key]
    public int MovieId { get; set; }
    public int? CategoryId{ get; set; }    
    [Required]
    public string Title { get; set; }
    [Required]
    public int Year { get; set; }
    public string? Director { get; set; }
    public string? Rating { get; set; } //Navigation Property
    public bool Edited { get; set; }
    public string? LentTo { get; set; }
    public bool CopiedToPlex { get; set; }
    // Notes field that's limited to 25 characters
    [StringLength(25)]
    public string? Notes { get; set; }

}