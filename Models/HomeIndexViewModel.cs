using Microsoft.AspNetCore.Mvc.Rendering;
namespace PUPalit.Models;

public class HomeIndexViewModel
{
    // What the user typed in the search box (FR-SBM-2) Priority M
    // The system shall allow keyword search across listing titles and descriptions.
    public string? Q { get; set; }

    // The filters (FR-SBM-3) Priority M
    // The system shall allow filtering by category, price range, condition, and course/subject.
    public int? CategoryId { get; set; }
    public ItemCondition? Condition { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Course { get; set; }

    // How to sort the results (FR-SBM-4) Priority S
    // The system shall allow sorting by newest/oldest or lowest/highest price. 
    public string Sort { get; set; } = "newest"; //newest sets a default value if the user did not used filter

    // Pagination (FR-SBM-1) Priority M
    // The system shall display available listings on a home page with pagination.
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }

    // The results and the category dropdown
    public List<Listing> Listings { get; set; } = new();
    public SelectList? Categories { get; set; }


    public string Tab { get; set; } = "all";
    public int Take { get; set; } = 12;
    public bool HasMore { get; set; }
    public List<FeedItem> Feed { get; set; } = new();
    public List<CampusEvent> Events { get; set; } = new();
}

public record FeedItem(string Type, int Id, string Title, decimal? Amount, DateTime Date, string? Photo);