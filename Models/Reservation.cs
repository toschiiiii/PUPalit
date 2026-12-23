using System.ComponentModel.DataAnnotations;

namespace PUPalit.Models;

public enum ReservationStatus { Pending, Confirmed, Declined }

public class Reservation
{
    public int Id { get; set; }

    public int ListingId { get; set; }
    public Listing? Listing { get; set; }

    public string BuyerId { get; set; } = string.Empty;
    public ApplicationUser? Buyer { get; set; }

    [StringLength(200)]
    public string? Note { get; set; }

    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
}