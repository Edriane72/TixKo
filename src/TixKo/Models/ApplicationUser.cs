using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TixKo.Models;

/// <summary>
/// Custom Identity user for TixKo supporting both PUP Students and Event Organizers.
/// </summary>
public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(120)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "PUP Campus / Branch")]
    public string CampusBranch { get; set; } = "PUP Sta. Mesa (Main)";

    /// <summary>
    /// PUP Student Number (applicable for Student accounts; nullable for Organizers).
    /// </summary>
    [StringLength(30)]
    [Display(Name = "Student Number")]
    public string? StudentNumber { get; set; }

    /// <summary>
    /// Hosting organization or department name (applicable for Organizer accounts; nullable for Students).
    /// </summary>
    [StringLength(150)]
    [Display(Name = "Organization / Department Name")]
    public string? OrganizationName { get; set; }

    [StringLength(100)]
    [Display(Name = "College / Department")]
    public string? CollegeOrDepartment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
