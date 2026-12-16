using System.ComponentModel.DataAnnotations;

namespace PUPalit.Models;

public class SellerProfileViewModel
{
    [Required, StringLength(100), Display(Name = "Shop Name")]
    public string ShopName { get; set; } = string.Empty;

    [Display(Name = "Shop Photo")]
    public IFormFile? Photo { get; set; }

    public string? ExistingPhotoPath { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required, Display(Name = "Seller Type")]
    public SellerType SellerType { get; set; }

    [Display(Name = "Categories")]
    public List<int> SelectedCategoryIds { get; set; } = [];
    public List<Category> AvailableCategories { get; set; } = [];
}
