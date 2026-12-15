using System.ComponentModel.DataAnnotations;

namespace PUPalit.Models;

public class CampusEvent
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Location { get; set; } = string.Empty;

    [Display(Name = "Starts at")]
    public DateTime StartsAt { get; set; }
}