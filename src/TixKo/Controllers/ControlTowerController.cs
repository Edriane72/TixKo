//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using System.Security.Claims;
//using TixKo.Data;
//using TixKo.Models;

//namespace TixKo.Controllers
//{
//    [Authorize(Roles = "Organizer")]
//    public class ControlTowerController : Controller
//    {
//        private readonly ApplicationDbContext _context;

//        public ControlTowerController(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        // GET: /ControlTower (Organizer Dashboard & Attendee Manifest)
//        [HttpGet]
//        public async Task<IActionResult> Index(string? manifestSearch)
//        {
//            var organizerId = GetCurrentUserId();

//            var events = await _context.Events
//                .Include(e => e.EventCategory)
//                .Include(e => e.TicketTypes)
//                .Include(e => e.TicketOrders)
//                    .ThenInclude(t => t.Student)
//                .Include(e => e.TicketOrders)
//                    .ThenInclude(t => t.TicketType)
//                .Where(e => e.OrganizerId == organizerId)
//                .OrderBy(e => e.EventDate)
//                .ToListAsync();

//            if (!string.IsNullOrWhiteSpace(manifestSearch))
//            {
//                ViewBag.ManifestSearch = manifestSearch.Trim();
//            }

//            return View(events);
//        }

//        // GET: /ControlTower/CreateEvent
//        [HttpGet]
//        public IActionResult CreateEvent()
//        {
//            return View(new Event { EventDate = DateTime.Today.AddDays(7) });
//        }

//        // POST: /ControlTower/CreateEvent
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> CreateEvent(Event model, string tierName, decimal tierPrice, int tierCapacity)
//        {
//            if (!ModelState.IsValid)
//            {
//                return View(model);
//            }

//            model.OrganizerId = GetCurrentUserId();
//            model.Status = EventStatus.Draft;

//            if (!string.IsNullOrWhiteSpace(tierName) && tierCapacity > 0)
//            {
//                model.TicketTypes.Add(new TicketType
//                {
//                    Name = tierName.Trim(),
//                    Price = tierPrice,
//                    SeatCapacity = tierCapacity
//                });
//            }

//            _context.Events.Add(model);
//            await _context.SaveChangesAsync();

//            TempData["Success"] = "Draft event created.";
//            return RedirectToAction(nameof(Index));
//        }

//        // POST: /ControlTower/AddTicketType
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> AddTicketType(int eventId, string name, decimal price, string? badgeLabel, int seatCapacity)
//        {
//            var organizerId = GetCurrentUserId();
//            var ev = await _context.Events.FirstOrDefaultAsync(e => e.EventId == eventId && e.OrganizerId == organizerId);

//            if (ev == null)
//            {
//                return NotFound();
//            }

//            if (string.IsNullOrWhiteSpace(name) || seatCapacity <= 0)
//            {
//                TempData["Error"] = "Ticket type name and positive seat capacity are required.";
//                return RedirectToAction(nameof(Index));
//            }

//            _context.TicketTypes.Add(new TicketType
//            {
//                EventId = eventId,
//                Name = name.Trim(),
//                Price = price,
//                BadgeLabel = badgeLabel?.Trim(),
//                SeatCapacity = seatCapacity
//            });

//            await _context.SaveChangesAsync();
//            TempData["Success"] = $"Added ticket type '{name}'.";
//            return RedirectToAction(nameof(Index));
//        }

//        // POST: /ControlTower/Publish/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Publish(int id)
//        {
//            var organizerId = GetCurrentUserId();
//            var ev = await _context.Events
//                .Include(e => e.TicketTypes)
//                .FirstOrDefaultAsync(e => e.EventId == id && e.OrganizerId == organizerId);

//            if (ev == null)
//            {
//                return NotFound();
//            }

//            if (!ev.TicketTypes.Any(tt => tt.SeatCapacity > 0))
//            {
//                TempData["Error"] = "Add at least one ticket type with seats before publishing.";
//                return RedirectToAction(nameof(Index));
//            }

//            ev.Status = EventStatus.Published;
//            await _context.SaveChangesAsync();

//            TempData["Success"] = $"'{ev.Title}' is now published.";
//            return RedirectToAction(nameof(Index));
//        }

//        // POST: /ControlTower/CancelEvent/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> CancelEvent(int id)
//        {
//            var organizerId = GetCurrentUserId();
//            var ev = await _context.Events
//                .Include(e => e.TicketOrders)
//                .FirstOrDefaultAsync(e => e.EventId == id && e.OrganizerId == organizerId);

//            if (ev == null)
//            {
//                return NotFound();
//            }

//            ev.Status = EventStatus.Cancelled;
//            foreach (var order in ev.TicketOrders.Where(t => t.Status == TicketOrderStatus.Confirmed))
//            {
//                order.Status = TicketOrderStatus.Cancelled;
//            }

//            await _context.SaveChangesAsync();

//            TempData["Success"] = $"'{ev.Title}' and its active reservations have been cancelled.";
//            return RedirectToAction(nameof(Index));
//        }

//        // POST: /ControlTower/CheckIn/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> CheckIn(int id)
//        {
//            var organizerId = GetCurrentUserId();
//            var order = await _context.TicketOrders
//                .Include(t => t.Event)
//                .FirstOrDefaultAsync(t => t.TicketOrderId == id && t.Event != null && t.Event.OrganizerId == organizerId);

//            if (order == null)
//            {
//                return NotFound();
//            }

//            if (order.Status == TicketOrderStatus.Cancelled)
//            {
//                TempData["Error"] = "Cannot check in a cancelled ticket.";
//                return RedirectToAction(nameof(Index));
//            }

//            order.Status = TicketOrderStatus.CheckedIn;
//            order.CheckedInAt = DateTime.Now;
//            await _context.SaveChangesAsync();

//            TempData["Success"] = $"Checked in {order.ReferenceCode}.";
//            return RedirectToAction(nameof(Index));
//        }

//        private string GetCurrentUserId()
//        {
//            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
//        }
//    }
//}
