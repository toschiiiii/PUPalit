namespace PUPalit.Models;

public class StatsViewModel
{
    public int ActiveListings { get; set; }
    public int TotalUsers { get; set; }
    public int ItemsSold { get; set; }
    public List<CategoryCount> TopCategories { get; set; } = new();
    public bool IsSuspended { get; set; }
}

public class CategoryCount
{
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; }
}