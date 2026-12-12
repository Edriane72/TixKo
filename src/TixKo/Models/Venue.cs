namespace TixKo.Models;

public class Venue
{
    public int VenueId { get; set; }
    public string VenueName { get; set; } = string.Empty;

    public int CampusId { get; set; }
    public Campus? Campus { get; set; }

    public string? VenueDescription { get; set; }

    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    public ICollection<Event> Events { get; set; } = new List<Event>();
}