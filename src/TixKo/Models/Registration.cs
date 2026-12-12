namespace TixKo.Models;

public class Registration
{
    public int RegistrationId { get; set; }

    public int OrderItemId { get; set; }
    public OrderItem? OrderItem { get; set; }

    public int EventId { get; set; } // denormalized, must match the order's event
    public Event? Event { get; set; }

    public string StudentNumber { get; set; } = string.Empty; // ticket holder
    public Attendee? Attendee { get; set; }

    public int EventSeatId { get; set; }
    public EventSeat? EventSeat { get; set; }

    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
    public RegistrationStatus RegistrationStatus { get; set; } = RegistrationStatus.Pending;
    public DateTime? CancelledAt { get; set; }

    public Ticket? Ticket { get; set; }
}