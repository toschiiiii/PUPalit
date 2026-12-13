using System.ComponentModel.DataAnnotations;

namespace PUPalit.Models;

public enum ItemType { NonPerishable, Perishable }

public enum ListingStatus { Available, Reserved, Sold }

public enum ItemCondition { New, LikeNew, Good, Fair }

public class Listing
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(0, 100000)]
    public decimal Price { get; set; }

    public ItemCondition Condition { get; set; } = ItemCondition.Good;

    public ItemType ItemType { get; set; }

    public ListingStatus Status { get; set; } = ListingStatus.Available;

    public DateTime PostedAt { get; set; } = DateTime.UtcNow;
}