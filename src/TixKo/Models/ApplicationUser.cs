using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TixKo.Models
{
    public enum UserRole
    {
        Student,
        Organizer
    }

    public class ApplicationUser : IdentityUser
    {
        [Required, StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        public UserRole Role { get; set; } = UserRole.Student;

        [StringLength(30)]
        public string? StudentNumber { get; set; }

        [StringLength(120)]
        public string? CollegeOrProgram { get; set; }

        [StringLength(60)]
        public string? HomeCampusBranch { get; set; }

        [StringLength(100)]
        public string? AccessibleCampusLines { get; set; }

        public ICollection<Event> OrganizedEvents { get; set; } = new List<Event>();
        public ICollection<TicketOrder> TicketOrders { get; set; } = new List<TicketOrder>();
    }
}
