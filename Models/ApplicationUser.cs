using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace PUPalit.Models;

public enum UserType { Student, LocalBusiness }

public enum ContactMethod { InAppChat, Email }

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(60), Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(60), Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string FullName => $"{FirstName} {LastName}".Trim();

    [Required, StringLength(140)]
    public string ProfileHandle { get; set; } = string.Empty;

    // Null for local business stall owners (they are not students)
    [StringLength(20)]
    public string? StudentId { get; set; }

    [StringLength(100)]
    public string? College { get; set; }

    [StringLength(100)]
    public string? Course { get; set; }

    public int? YearLevel { get; set; }

    public string? PhotoPath { get; set; }

    public SellerProfile? SellerProfile { get; set; }

    public ContactMethod ContactPreference { get; set; } = ContactMethod.InAppChat;

    public UserType UserType { get; set; } = UserType.Student;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}