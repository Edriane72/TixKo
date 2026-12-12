//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using System.Security.Claims;
//using TixKo.Data;
//using TixKo.Models;

//namespace TixKo.Controllers
//{
//    [Authorize(Roles = "Student")]
//    public class TicketsController : Controller
//    {
//        private readonly ApplicationDbContext _context;

//        public TicketsController(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        // GET: /Tickets/MyTickets
//        [HttpGet]
//        public async Task<IActionResult> MyTickets(string tab = "Upcoming")
//        {
//            var userId = GetCurrentUserId();
//            var now = DateTime.Now;

//            var tickets = await _context.TicketOrders
//                .Include(t => t.Event)
//                .Include(t => t.TicketType)
//                .Where(t => t.StudentId == userId)
//                .OrderByDescending(t => t.ReservedAt)
//                .ToListAsync();

//            var filtered = tab switch
//            {
//                "Cancelled" => tickets.Where(t => t.Status == TicketOrderStatus.Cancelled).ToList(),
//                "Past" => tickets.Where(t => t.Status != TicketOrderStatus.Cancelled && t.Event != null && t.Event.EventDate < now).ToList(),
//                _ => tickets.Where(t => t.Status != TicketOrderStatus.Cancelled && (t.Event == null || t.Event.EventDate >= now)).ToList()
//            };

//            ViewBag.ActiveTab = tab;
//            return View(filtered);
//        }

//        // POST: /Tickets/Book
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Book(int eventId, int ticketTypeId)
//        {
//            var userId = GetCurrentUserId();
//            if (string.IsNullOrEmpty(userId))
//            {
//                return Challenge();
//            }

//            using var transaction = await _context.Database.BeginTransactionAsync();

//            var ev = await _context.Events
//                .Include(e => e.TicketTypes)
//                .FirstOrDefaultAsync(e => e.EventId == eventId && e.Status == EventStatus.Published);

//            if (ev == null)
//            {
//                return NotFound("Event not found or not published.");
//            }

//            var ticketType = ev.TicketTypes.FirstOrDefault(tt => tt.TicketTypeId == ticketTypeId);
//            if (ticketType == null)
//            {
//                return BadRequest("Invalid ticket type.");
//            }

//            var alreadyBooked = await _context.TicketOrders.AnyAsync(t =>
//                t.EventId == eventId &&
//                t.StudentId == userId &&
//                t.Status != TicketOrderStatus.Cancelled);

//            if (alreadyBooked)
//            {
//                TempData["Error"] = "You already have an active ticket for this event.";
//                return RedirectToAction("Details", "Events", new { id = eventId });
//            }

//            var activeBookingsCount = await _context.TicketOrders.CountAsync(t =>
//                t.TicketTypeId == ticketTypeId &&
//                t.Status != TicketOrderStatus.Cancelled);

//            if (activeBookingsCount >= ticketType.SeatCapacity)
//            {
//                TempData["Error"] = "No seats remaining for this ticket type.";
//                return RedirectToAction("Details", "Events", new { id = eventId });
//            }

//            var referenceCode = await GenerateUniqueReferenceCodeAsync();

//            var order = new TicketOrder
//            {
//                EventId = eventId,
//                TicketTypeId = ticketTypeId,
//                StudentId = userId,
//                ReferenceCode = referenceCode,
//                Status = TicketOrderStatus.Confirmed,
//                ReservedAt = DateTime.Now
//            };

//            _context.TicketOrders.Add(order);
//            await _context.SaveChangesAsync();
//            await transaction.CommitAsync();

//            TempData["Success"] = $"Ticket confirmed! Reference Code: {order.ReferenceCode}";
//            return RedirectToAction(nameof(MyTickets));
//        }

//        // POST: /Tickets/Cancel/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Cancel(int id)
//        {
//            var userId = GetCurrentUserId();

//            var order = await _context.TicketOrders
//                .FirstOrDefaultAsync(t => t.TicketOrderId == id && t.StudentId == userId);

//            if (order == null)
//            {
//                return NotFound();
//            }

//            if (order.Status == TicketOrderStatus.CheckedIn)
//            {
//                TempData["Error"] = "Checked-in tickets cannot be cancelled.";
//                return RedirectToAction(nameof(MyTickets));
//            }

//            order.Status = TicketOrderStatus.Cancelled;
//            await _context.SaveChangesAsync();

//            TempData["Success"] = $"Ticket {order.ReferenceCode} has been cancelled.";
//            return RedirectToAction(nameof(MyTickets));
//        }

//        private string GetCurrentUserId()
//        {
//            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
//        }

//        private async Task<string> GenerateUniqueReferenceCodeAsync()
//        {
//            string code;
//            do
//            {
//                var randomSuffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
//                code = $"TXK-{DateTime.Now.Year}-{randomSuffix}";
//            }
//            while (await _context.TicketOrders.AnyAsync(t => t.ReferenceCode == code));

//            return code;
//        }
//    }
//}
