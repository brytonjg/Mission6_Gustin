using System.ComponentModel.DataAnnotations;

namespace Mission6_Assignment.Models;

public class Category
{
    [Key]
    public int CategoryId { get; set; }
    [Required]
    public string CategoryName { get; set; }
}