using System.ComponentModel.DataAnnotations;

namespace TixKo.ViewModels;

public class EventFormViewModel
{
    public int EventId { get; set; }

    [Required, StringLength(150), Display(Name = "Event Title")]
    public string EventName { get; set; } = string.Empty;

    [Required, StringLength(500), Display(Name = "Description")]
    public string EventDescription { get; set; } = string.Empty;

    [StringLength(300), Display(Name = "Who can attend (optional)")]
    public string? EligibilityDescription { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a category."), Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a venue."), Display(Name = "Venue")]
    public int VenueId { get; set; }

    [Display(Name = "Starts")]
    public DateTime StartDateTime { get; set; }

    [Display(Name = "Ends")]
    public DateTime EndDateTime { get; set; }

    [Display(Name = "Registration Deadline")]
    public DateTime RegistrationDeadline { get; set; }

    public List<TicketTierInput> Tiers { get; set; } = new();
}

public class TicketTierInput
{
    public int TicketTypeId { get; set; }

    [Required, StringLength(80)]
    public string TicketTier { get; set; } = string.Empty;

    [StringLength(200)]
    public string? TicketTierDescription { get; set; }

    [Range(0, 100000)]
    public decimal Price { get; set; }

    [Range(1, 50000)]
    public int QuantityTotal { get; set; }
}
