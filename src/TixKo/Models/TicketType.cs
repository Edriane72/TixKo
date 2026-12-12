namespace TixKo.Models;

public class TicketType
{
    public int TicketTypeId { get; set; }

    public int EventId { get; set; }
    public Event? Event { get; set; }

    public string TicketTier { get; set; } = string.Empty;
    public string? TicketTierDescription { get; set; }
    public decimal Price { get; set; }
    public int QuantityTotal { get; set; }

    public ICollection<EventSeat> EventSeats { get; set; } = new List<EventSeat>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}