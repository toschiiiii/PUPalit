using System.ComponentModel.DataAnnotations;

namespace PUPalit.Models;

public class Report
{
    public int Id { get; set; }

    public int ListingId { get; set; }

    public Listing? Listing { get; set; }

    [Required, StringLength(500)]
    public string Reason { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}