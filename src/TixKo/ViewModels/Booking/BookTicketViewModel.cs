using System.ComponentModel.DataAnnotations;

namespace TixKo.ViewModels.Booking;

public class BookTicketViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Event selection is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid event selected.")]
    public int EventId { get; set; }

    [Required(ErrorMessage = "Please choose a ticket tier.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid ticket tier selected.")]
    public int TicketTypeId { get; set; }

    [Range(1, 1, ErrorMessage = "Only 1 boarding pass per student is allowed per event.")]
    public int Quantity { get; set; } = 1;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EventId <= 0)
        {
            yield return new ValidationResult("A valid published event is required.", new[] { nameof(EventId) });
        }

        if (TicketTypeId <= 0)
        {
            yield return new ValidationResult("A valid ticket tier must be selected.", new[] { nameof(TicketTypeId) });
        }
    }
}

public class CancelBookingViewModel
{
    [Required(ErrorMessage = "Ticket ID is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid boarding pass identifier.")]
    public int TicketId { get; set; }

    [StringLength(250, ErrorMessage = "Cancellation reason cannot exceed 250 characters.")]
    public string? Reason { get; set; }
}
