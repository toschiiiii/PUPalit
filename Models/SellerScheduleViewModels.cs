using System.ComponentModel.DataAnnotations;

namespace PUPalit.Models;

public class SellerScheduleViewModel
{
    [Display(Name = "Day")]
    public DayOfWeek Day { get; set; } = DayOfWeek.Monday;

    [DataType(DataType.Time)]
    [Display(Name = "From")]
    public TimeOnly StartTime { get; set; } = new TimeOnly(8, 0);

    [DataType(DataType.Time)]
    [Display(Name = "To")]
    public TimeOnly EndTime { get; set; } = new TimeOnly(17, 0);

    [Display(Name = "Lagoon Zone")]
    public int? LagoonZoneId { get; set; }
}
public class SellerSchedulePageViewModel
{
    public List<SellerSchedule> Schedules { get; set; } = new List<SellerSchedule>();
    public List<LagoonZone> LagoonZones { get; set; } = new List<LagoonZone>();
    public SellerScheduleViewModel NewTimeSlot { get; set; } = new SellerScheduleViewModel();
}

public class SellerScheduleEditViewModel
{
    public int Id { get; set; }
    public List<SellerSchedule> Schedules { get; set; } = new List<SellerSchedule>();
    public List<LagoonZone> LagoonZones { get; set; } = new List<LagoonZone>();
    public SellerScheduleViewModel TimeSlot { get; set; } = new SellerScheduleViewModel();
}
