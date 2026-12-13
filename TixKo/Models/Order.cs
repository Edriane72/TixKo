namespace TixKo.Models;

public class Order
{
    public int OrderId { get; set; }

    public string StudentNumber { get; set; } = string.Empty; // buyer
    public Attendee? Attendee { get; set; }

    public int EventId { get; set; }
    public Event? Event { get; set; }

    public string OrderReferenceCode { get; set; } = string.Empty;
    public DateTime OrderDateTime { get; set; } = DateTime.UtcNow;
    public decimal OrderAmount { get; set; }
    public DateTime PaymentDueAt { get; set; }
    public OrderStatus OrderStatus { get; set; } = OrderStatus.PendingPayment;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}