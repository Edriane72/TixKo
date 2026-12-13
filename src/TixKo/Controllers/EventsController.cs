using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TixKo.Data;
using TixKo.Models;

namespace TixKo.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search, string? branch, string? category, DateTime? date)
        {
            ViewBag.Categories = await _context.Categories.AsNoTracking().OrderBy(c => c.CategoryName).ToListAsync();
            ViewBag.Campuses = await _context.Campuses.AsNoTracking().OrderBy(c => c.CampusId).ToListAsync();

            var query = _context.Events
                .AsNoTracking()
                .Include(e => e.Category)
                .Include(e => e.Venue).ThenInclude(v => v!.Campus)
                .Include(e => e.TicketTypes)
                .Include(e => e.Registrations)
                .Where(e => e.EventStatus == EventStatus.Published && e.StartDateTime >= DateTime.Today);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(e =>
                    e.EventName.ToLower().Contains(term) ||
                    e.EventDescription.ToLower().Contains(term) ||
                    e.Venue!.VenueName.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(branch) && !branch.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(e => e.Venue!.Campus!.CampusName == branch);
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(e => e.Category!.CategoryName == category);
            }

            if (date.HasValue)
            {
                query = query.Where(e => e.StartDateTime.Date == date.Value.Date);
            }

            return View(await query.OrderBy(e => e.StartDateTime).ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var ev = await _context.Events
                .AsNoTracking()
                .Include(e => e.Organizer)
                .Include(e => e.Venue).ThenInclude(v => v!.Campus)
                .Include(e => e.TicketTypes).ThenInclude(t => t.OrderItems).ThenInclude(i => i.Registrations)
                .FirstOrDefaultAsync(e => e.EventId == id && e.EventStatus == EventStatus.Published);

            if (ev == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId != null)
            {
                ViewBag.ExistingTicket = await _context.Tickets
                    .AsNoTracking()
                    .FirstOrDefaultAsync(t =>
                        t.Registration!.EventId == id &&
                        t.Registration.Attendee!.UserId == userId &&
                        t.Registration.RegistrationStatus != RegistrationStatus.Cancelled);
            }

            return View(ev);
        }
    }
}
