using System.ComponentModel.DataAnnotations;

namespace PUPalit.Models;

public enum SellerType
{
    [Display(Name = "Student Latag")]
    StudentLatag,
    [Display(Name = "Local Business")]
    LocalBusiness
}

public class SellerProfile
{
    public int Id { get; set; }

    [Required]
    public string SellerId { get; set; } = string.Empty;
    public ApplicationUser? Seller { get; set; }

    [Required, StringLength(100), Display(Name = "Shop Name")]
    public string ShopName { get; set; } = string.Empty;

    public string? PhotoPath { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required, Display(Name = "Seller Type")]
    public SellerType SellerType { get; set; }

    public DateOnly? SellingTodayDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Category> Categories { get; set; } = [];

    public ICollection<SellerSchedule> Schedules { get; set; } = [];

    public static DateOnly PhilippineToday() => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(8));

    public bool IsSellingToday => SellingTodayDate == PhilippineToday();
}
