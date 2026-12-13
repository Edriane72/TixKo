using Microsoft.AspNetCore.Identity;

namespace TixKo.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Login only. Email, password hash, and roles
        // already come from IdentityUser.
        // Attendee, Organizer, and Admin link to this via UserId.
    }
}