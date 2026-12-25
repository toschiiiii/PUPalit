using System.ComponentModel.DataAnnotations;

namespace PUPalit.Models;

public class Message
{

    public string? BuyerId { get; set; }   
    public string? SenderId { get; set; }  

    public int Id { get; set; }

    public int ListingId { get; set; }

    public Listing? Listing { get; set; }

    [Required, StringLength(50)]
    public string SenderName { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Body { get; set; } = string.Empty;

    public DateTime SentAt { get; set; }
}