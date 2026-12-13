using TixKo.Models;

namespace TixKo.ViewModels;

public class ProfileViewModel
{
    public string Email { get; set; } = string.Empty;
    public Attendee? Attendee { get; set; }
    public Organizer? Organizer { get; set; }
    public List<Campus> Campuses { get; set; } = new();
    public int ActivePasses { get; set; }
    public int TotalPasses { get; set; }
    public List<Registration> RecentPasses { get; set; } = new();
    public List<Event> HostedEvents { get; set; } = new();
    public int TotalHostedBookings { get; set; }
}
