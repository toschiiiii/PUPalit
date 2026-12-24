using System.ComponentModel.DataAnnotations;

namespace PUPalit.Models;

public class SellerSchedule
{
    public int Id { get; set; }
    public int SellerProfileId { get; set; }
    public SellerProfile? SellerProfile { get; set; }
    public DayOfWeek Day { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int? LagoonZoneId { get; set; }
    public LagoonZone? LagoonZone { get; set; }
    public int SortOrder
    {
        get
        {
            if (Day == DayOfWeek.Sunday)
                return 7;
            else 
                return (int)Day;
        }
    }
}
