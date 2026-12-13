namespace TixKo.Models;

public class Ticket
{
    public int TicketId { get; set; }

    public int RegistrationId { get; set; }
    public Registration? Registration { get; set; }

    public string TicketCode { get; set; } = string.Empty;
    public string QrCodeToken { get; set; } = string.Empty;
    public TicketStatus TicketStatus { get; set; } = TicketStatus.Valid;
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CancelledAt { get; set; }

    public ICollection<CheckIn> CheckIns { get; set; } = new List<CheckIn>();
}