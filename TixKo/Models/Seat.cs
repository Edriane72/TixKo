namespace TixKo.Models;

public class Seat
{
    public int SeatId { get; set; }

    public int VenueId { get; set; }
    public Venue? Venue { get; set; }

    public string Section { get; set; } = string.Empty;
    public string RowLabel { get; set; } = string.Empty;
    public string SeatNumber { get; set; } = string.Empty;
}