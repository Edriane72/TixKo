using System.ComponentModel.DataAnnotations;

namespace TixKo.Models
{
    public enum EventStatus
    {
        Draft,
        Published,
        Cancelled
    }

    public class Event
    {
        public int EventId { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required, StringLength(60)]
        public string CampusBranch { get; set; } = string.Empty;

        [Required, StringLength(120)]
        public string Venue { get; set; } = string.Empty;

        public DateTime EventDate { get; set; }

        [StringLength(40)]
        public string? TimeSlot { get; set; }

        public bool OpenToAllBranches { get; set; } = true;

        public EventStatus Status { get; set; } = EventStatus.Draft;

        public int? EventCategoryId { get; set; }
        public EventCategory? EventCategory { get; set; }

        [Required]
        public string OrganizerId { get; set; } = string.Empty;
        public ApplicationUser? Organizer { get; set; }

        public ICollection<TicketType> TicketTypes { get; set; } = new List<TicketType>();
        public ICollection<TicketOrder> TicketOrders { get; set; } = new List<TicketOrder>();
    }
}
