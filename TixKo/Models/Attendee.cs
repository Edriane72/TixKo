namespace TixKo.Models;

public class Attendee
{
    public string StudentNumber { get; set; } = string.Empty; // PK

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int CampusId { get; set; }
    public Campus? Campus { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string PupEmail { get; set; } = string.Empty;
    public string? PersonalEmail { get; set; }
    public string Program { get; set; } = string.Empty;
    public int YearLevel { get; set; }
    public string Block { get; set; } = string.Empty;

    public string? VerificationDocument { get; set; }
    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Unverified;
    public int? VerifiedById { get; set; }
    public Admin? VerifiedBy { get; set; }
    public DateTime? VerifiedAt { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}