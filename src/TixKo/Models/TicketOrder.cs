using System.ComponentModel.DataAnnotations;

namespace TixKo.Models
{
    public enum TicketOrderStatus
    {
        Confirmed,
        Cancelled,
        CheckedIn
    }

    public class TicketOrder
    {
        public int TicketOrderId { get; set; }

        [Required, StringLength(30)]
        public string ReferenceCode { get; set; } = string.Empty;

        public TicketOrderStatus Status { get; set; } = TicketOrderStatus.Confirmed;

        public DateTime ReservedAt { get; set; } = DateTime.UtcNow;

        public DateTime? CheckedInAt { get; set; }

        public int EventId { get; set; }
        public Event? Event { get; set; }

        public int TicketTypeId { get; set; }
        public TicketType? TicketType { get; set; }

        [Required]
        public string StudentId { get; set; } = string.Empty;
        public ApplicationUser? Student { get; set; }
    }
}
