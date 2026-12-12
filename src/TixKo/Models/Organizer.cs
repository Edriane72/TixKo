namespace TixKo.Models;

public class Organizer
{
    public int OrganizerId { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public string OrganizerName { get; set; } = string.Empty;
    public string College { get; set; } = string.Empty;

    public int CampusId { get; set; }
    public Campus? Campus { get; set; }

    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Pending;
    public int? VerifiedById { get; set; }
    public Admin? VerifiedBy { get; set; }
    public DateTime? VerifiedAt { get; set; }

    public ActiveStatus Status { get; set; } = ActiveStatus.Active;

    public ICollection<Event> Events { get; set; } = new List<Event>();
}