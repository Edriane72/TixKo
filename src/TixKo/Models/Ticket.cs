using System.ComponentModel.DataAnnotations;

namespace TixKo.Models
{
    public enum TicketStatus
    {
        Confirmed,
        Cancelled,
        CheckedIn
    }

    public class Ticket
    {
        public int TicketId { get; set; }

        [Required, StringLength(30)]
        public string ReferenceCode { get; set; } = string.Empty;

        public TicketStatus Status { get; set; } = TicketStatus.Confirmed;

        public DateTime ReservedAt { get; set; } = DateTime.UtcNow;

        public DateTime? CheckedInAt { get; set; }

        public int EventId { get; set; }
        public Event? Event { get; set; }

        public int TicketTierId { get; set; }
        public TicketTier? TicketTier { get; set; }

        public int StudentId { get; set; }
        public User? Student { get; set; }
    }
}
