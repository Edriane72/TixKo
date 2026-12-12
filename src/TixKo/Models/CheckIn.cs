namespace TixKo.Models;

public class CheckIn
{
    public int CheckInId { get; set; }

    public int? TicketId { get; set; } // null when the QR matches no ticket
    public Ticket? Ticket { get; set; }

    public DateTime CheckInTime { get; set; } = DateTime.UtcNow;

    public int ScannedById { get; set; }
    public Organizer? ScannedBy { get; set; }

    public ScanResult ScanResult { get; set; }
}