namespace PUPalit.Models;

public class SellerDirectoryViewModel
{
    public List<SellerDirectoryItemViewModel> Sellers { get; set; } = new List<SellerDirectoryItemViewModel>();
    public List<Category> Categories { get; set; } = new List<Category>();
    public List<int> CategoryIds { get; set; } = new List<int>();
    public bool SellingToday { get; set; }
}

public class SellerDirectoryItemViewModel
{
    public string ShopName { get; set; } = string.Empty;
    public string? PhotoPath { get; set; }
    public SellerType SellerType { get; set; }
    public string ProfileHandle { get; set; } = string.Empty;
    public bool IsSellingToday { get; set; }
    public List<string> Categories { get; set; } = new List<string>();
}
