namespace TixKo.Models;

public class Campus
{
    public int CampusId { get; set; }
    public string CampusName { get; set; } = string.Empty;

    public ICollection<Attendee> Attendees { get; set; } = new List<Attendee>();
    public ICollection<Organizer> Organizers { get; set; } = new List<Organizer>();
    public ICollection<Venue> Venues { get; set; } = new List<Venue>();
    public ICollection<Admin> Admins { get; set; } = new List<Admin>();
}
