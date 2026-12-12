namespace TixKo.Models;

public class Event
{
    public int EventId { get; set; }

    public int OrganizerId { get; set; }
    public Organizer? Organizer { get; set; }

    public int VenueId { get; set; }
    public Venue? Venue { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public string EventName { get; set; } = string.Empty;
    public string EventDescription { get; set; } = string.Empty;
    public string? EligibilityDescription { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public EventStatus EventStatus { get; set; } = EventStatus.Draft;
    public DateTime RegistrationDeadline { get; set; }
    public int Capacity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<TicketType> TicketTypes { get; set; } = new List<TicketType>();
    public ICollection<EventSeat> EventSeats { get; set; } = new List<EventSeat>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}