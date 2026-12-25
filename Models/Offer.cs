using System.ComponentModel.DataAnnotations;

namespace PUPalit.Models;

public enum OfferStatus { Pending, Accepted, Declined, Countered }

public class Offer
{
    public int Id { get; set; }

    public int ListingId { get; set; }

    public Listing? Listing { get; set; }

    [Required, StringLength(50)]
    public string BuyerName { get; set; } = string.Empty;

    [StringLength(255)]
    public string? BuyerId { get; set; }

    [Range(0.01, 100000)]
    public decimal Amount { get; set; }

    public OfferStatus Status { get; set; } = OfferStatus.Pending;

    [Range(0.01, 100000)]
    public decimal? CounterAmount { get; set; }

    public DateTime CreatedAt { get; set; }
}