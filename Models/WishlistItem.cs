namespace PUPalit.Models;

// One saved listing in a user's wishlist 
public class WishlistItem
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }
    public int ListingId { get; set; }
    public Listing? Listing { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}