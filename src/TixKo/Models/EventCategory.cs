using System.ComponentModel.DataAnnotations;

namespace TixKo.Models
{
    public class EventCategory
    {
        public int EventCategoryId { get; set; }

        [Required, StringLength(60)]
        public string Name { get; set; } = string.Empty;

        [StringLength(30)]
        public string? BadgeCode { get; set; }

        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}
