using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TixKo.Data;
using TixKo.Models;
using TixKo.ViewModels;

namespace TixKo.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public ProfileController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var attendee = await _context.Attendees.AsNoTracking()
                .Include(a => a.Registrations)
                .FirstOrDefaultAsync(a => a.UserId == user.Id);

            var organizer = await _context.Organizers.AsNoTracking()
                .FirstOrDefaultAsync(o => o.UserId == user.Id);

            var recentPasses = attendee != null
                ? await _context.Registrations.AsNoTracking()
                    .Include(r => r.Event).ThenInclude(e => e!.Venue).ThenInclude(v => v!.Campus)
                    .Include(r => r.Ticket)
                    .Where(r => r.StudentNumber == attendee.StudentNumber && r.RegistrationStatus != RegistrationStatus.Cancelled)
                    .OrderByDescending(r => r.RegistrationDate)
                    .Take(3)
                    .ToListAsync()
                : new List<Registration>();

            var hostedEvents = organizer != null
                ? await _context.Events.AsNoTracking()
                    .Include(e => e.Venue).ThenInclude(v => v!.Campus)
                    .Include(e => e.Registrations)
                    .Where(e => e.OrganizerId == organizer.OrganizerId)
                    .OrderByDescending(e => e.StartDateTime)
                    .ToListAsync()
                : new List<Event>();

            return View(new ProfileViewModel
            {
                Email = user.Email ?? string.Empty,
                Attendee = attendee,
                Organizer = organizer,
                Campuses = await _context.Campuses.AsNoTracking().OrderBy(c => c.CampusId).ToListAsync(),
                ActivePasses = attendee?.Registrations.Count(r => r.RegistrationStatus != RegistrationStatus.Cancelled) ?? 0,
                TotalPasses = attendee?.Registrations.Count ?? 0,
                RecentPasses = recentPasses,
                HostedEvents = hostedEvents,
                TotalHostedBookings = hostedEvents.Sum(e => e.Registrations.Count(r => r.RegistrationStatus != RegistrationStatus.Cancelled))
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePreferences(
            int campusId,
            string? firstName,
            string? middleName,
            string? lastName,
            string? program,
            int yearLevel,
            string? block,
            string? organizerName,
            string? college)
        {
            var userId = _userManager.GetUserId(User);
            var attendee = await _context.Attendees.FirstOrDefaultAsync(a => a.UserId == userId);
            var organizer = await _context.Organizers.FirstOrDefaultAsync(o => o.UserId == userId);

            var valid = await _context.Campuses.AnyAsync(c => c.CampusId == campusId);

            if (valid && organizer != null &&
                !string.IsNullOrWhiteSpace(organizerName) && !string.IsNullOrWhiteSpace(college))
            {
                organizer.OrganizerName = organizerName.Trim();
                organizer.College = college.Trim();
                organizer.CampusId = campusId;
            }
            else if (valid && attendee != null &&
                !string.IsNullOrWhiteSpace(firstName) && !string.IsNullOrWhiteSpace(lastName) &&
                !string.IsNullOrWhiteSpace(program) && !string.IsNullOrWhiteSpace(block) && yearLevel > 0)
            {
                attendee.FirstName = firstName.Trim();
                attendee.MiddleName = middleName?.Trim();
                attendee.LastName = lastName.Trim();
                attendee.Program = program.Trim();
                attendee.YearLevel = yearLevel;
                attendee.Block = block.Trim();
                attendee.CampusId = campusId;
            }
            else
            {
                TempData["Error"] = "Please fill in all required profile fields.";
                return RedirectToAction(nameof(Index));
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Transit profile updated.";
            return RedirectToAction(nameof(Index));
        }
    }
}
