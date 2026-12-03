using System.ComponentModel.DataAnnotations;

namespace KauLostAndFound.Models;

public class Item
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
    [Required]
    public string Location { get; set; } = string.Empty;
    [DataType(DataType.Date)]
    [Display(Name = "Date found")]
    public DateTime DateFound { get; set; }
}
