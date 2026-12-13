namespace TixKo.Models;

public class EventSeat
{
    public int EventSeatId { get; set; }

    public int EventId { get; set; }
    public Event? Event { get; set; }

    public int SeatId { get; set; }
    public Seat? Seat { get; set; }

    public int TicketTypeId { get; set; }
    public TicketType? TicketType { get; set; }

    public SeatAvailability AvailabilityStatus { get; set; } = SeatAvailability.Available;
    public DateTime? ReservedUntil { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}