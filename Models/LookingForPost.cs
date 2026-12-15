using System.ComponentModel.DataAnnotations;

namespace PUPalit.Models;

public class LookingForPost
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string PosterName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(0.01, 100000)]
    public decimal? Budget { get; set; }

    public bool IsFound { get; set; }

    public DateTime CreatedAt { get; set; }
}