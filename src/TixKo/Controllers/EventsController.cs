//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using TixKo.Data;
//using TixKo.Models;

//namespace TixKo.Controllers
//{
//    public class EventsController : Controller
//    {
//        private readonly ApplicationDbContext _context;

//        public EventsController(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        // GET: /Events (Departure Board)
//        [HttpGet]
//        public async Task<IActionResult> Index(string? search, string? branch, string? category, DateTime? date)
//        {
//            var query = _context.Events
//                .Include(e => e.EventCategory)
//                .Include(e => e.TicketTypes)
//                .Include(e => e.TicketOrders)
//                .Where(e => e.Status == EventStatus.Published)
//                .AsQueryable();

//            if (!string.IsNullOrWhiteSpace(search))
//            {
//                var term = search.Trim().ToLower();
//                query = query.Where(e =>
//                    e.Title.ToLower().Contains(term) ||
//                    (e.Description != null && e.Description.ToLower().Contains(term)) ||
//                    e.Venue.ToLower().Contains(term));
//            }

//            if (!string.IsNullOrWhiteSpace(branch) && !branch.Equals("All", StringComparison.OrdinalIgnoreCase))
//            {
//                query = query.Where(e => e.CampusBranch == branch);
//            }

//            if (!string.IsNullOrWhiteSpace(category))
//            {
//                query = query.Where(e => e.EventCategory != null && e.EventCategory.Name == category);
//            }

//            if (date.HasValue)
//            {
//                query = query.Where(e => e.EventDate.Date == date.Value.Date);
//            }

//            var events = await query
//                .OrderBy(e => e.EventDate)
//                .ToListAsync();

//            return View(events);
//        }

//        // GET: /Events/Details/5
//        [HttpGet]
//        public async Task<IActionResult> Details(int id)
//        {
//            var ev = await _context.Events
//                .Include(e => e.Organizer)
//                .Include(e => e.EventCategory)
//                .Include(e => e.TicketTypes)
//                    .ThenInclude(tt => tt.TicketOrders)
//                .FirstOrDefaultAsync(e => e.EventId == id && e.Status == EventStatus.Published);

//            if (ev == null)
//            {
//                return NotFound();
//            }

//            return View(ev);
//        }
//    }
//}
