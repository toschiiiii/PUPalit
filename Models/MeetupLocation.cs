using System.ComponentModel.DataAnnotations;

namespace PUPalit.Models;

public class MeetupLocation
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;
}