using System.ComponentModel.DataAnnotations;

namespace TixKo.ViewModels.Booking;

public class BookTicketViewModel
{
    [Required(ErrorMessage = "Event selection is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid event selected.")]
    public int EventId { get; set; }

    [Required(ErrorMessage = "Please choose a ticket tier.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid ticket tier selected.")]
    public int TicketTypeId { get; set; }

    [Range(1, 1, ErrorMessage = "Only 1 boarding pass per student is allowed per event.")]
    public int Quantity { get; set; } = 1;
}
