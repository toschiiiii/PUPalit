using System.ComponentModel.DataAnnotations;

namespace PUPalit.Models;

public enum ItemType { NonPerishable, Perishable }

public enum ListingStatus { Available, Reserved, Sold }

public enum ItemCondition { New, Good, Fair }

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

    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public ItemType ItemType { get; set; }

    public ListingStatus Status { get; set; } = ListingStatus.Available;

    public DateTime PostedAt { get; set; } = DateTime.UtcNow;

    // The photos of this listing (FR-LM-1)
    public List<ListingPhoto> Photos { get; set; } = new();

    // meetup location
    [Display(Name = "Meetup location")]
    public int? MeetupLocationId { get; set; }
    public MeetupLocation? MeetupLocation { get; set; }
    public string? SellerId { get; set; }
    public ApplicationUser? Seller { get; set; }

    [StringLength(50), Display(Name = "Course/Subject")]
    public string? CourseSubject { get; set; }

    [Display(Name = "Active until")]
    public DateTime? ExpiresAt { get; set; }

    // How long a listing stays active: 3 days for perishable, 60 for the rest
    public static int ActiveDays(ItemType type) => type == ItemType.Perishable ? 3 : 60;
}