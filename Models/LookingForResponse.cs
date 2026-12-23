using System.ComponentModel.DataAnnotations;

namespace PUPalit.Models;

public enum ResponseStatus { Pending, Accepted, Declined }

public class LookingForResponse
{
    public int Id { get; set; }

    public int LookingForPostId { get; set; }

    public LookingForPost? LookingForPost { get; set; }

    public int ListingId { get; set; }

    public Listing? Listing { get; set; }

    [StringLength(200)]
    public string? Note { get; set; }

    public ResponseStatus Status { get; set; } = ResponseStatus.Pending;

    public DateTime CreatedAt { get; set; }
}