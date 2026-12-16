using System.ComponentModel.DataAnnotations;

namespace PUPalit.Models;

public class ListingPhoto
{
    public int Id { get; set; }

    // Which listing this photo belongs to
    public int ListingId { get; set; }
    public Listing? Listing { get; set; }

    // Where the image file is saved, like /uploads/abc123.jpg
    [Required, StringLength(260)]
    public string FilePath { get; set; } = string.Empty;
}