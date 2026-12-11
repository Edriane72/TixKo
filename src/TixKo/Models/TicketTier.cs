using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TixKo.Models
{
    public class TicketTier
    {
        public int TicketTierId { get; set; }

        [Required, StringLength(80)]
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [StringLength(40)]
        public string? BadgeLabel { get; set; }

        public int SeatCapacity { get; set; }

        public int EventId { get; set; }
        public Event? Event { get; set; }

        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
