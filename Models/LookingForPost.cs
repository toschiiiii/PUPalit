using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PUPalit.Models;

public enum LookingForStatus { Open, Found, Cancelled }

public class LookingForPost
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string PosterName { get; set; } = string.Empty;

    [StringLength(255)]
    public string? PosterId { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(0.01, 100000)]
    public decimal? Budget { get; set; }

    public LookingForStatus Status { get; set; } = LookingForStatus.Open;

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    [NotMapped]
    public bool IsActive => Status == LookingForStatus.Open && ExpiresAt >= DateTime.UtcNow;

    [NotMapped]
    public bool IsExpired => Status == LookingForStatus.Open && ExpiresAt < DateTime.UtcNow;
}