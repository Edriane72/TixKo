using System.ComponentModel.DataAnnotations;
using TixKo.Data;

namespace TixKo.ViewModels.Auth;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(120, ErrorMessage = "Full name cannot exceed 120 characters.")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select your account role.")]
    [Display(Name = "Account Type")]
    public string Role { get; set; } = RoleSeeder.StudentRole;

    [Required(ErrorMessage = "PUP Campus / Branch is required.")]
    [StringLength(100)]
    [Display(Name = "PUP Campus / Branch")]
    public string CampusBranch { get; set; } = "PUP Sta. Mesa (Main)";

    [StringLength(30, ErrorMessage = "Student number cannot exceed 30 characters.")]
    [Display(Name = "Student Number (for Students)")]
    public string? StudentNumber { get; set; }

    [StringLength(150, ErrorMessage = "Organization name cannot exceed 150 characters.")]
    [Display(Name = "Organization / Department Name (for Organizers)")]
    public string? OrganizationName { get; set; }

    [StringLength(100)]
    [Display(Name = "College / Department (Optional)")]
    public string? CollegeOrDepartment { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your password.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm Password")]
    [Compare("Password", ErrorMessage = "Password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
