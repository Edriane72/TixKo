using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Claims;
using TixKo.Data;
using TixKo.Models;
using TixKo.Services;

namespace TixKo.Controllers
{
    [Authorize]
    public class TicketsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TicketsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> MyTickets(string tab = "Upcoming")
        {
            var userId = GetCurrentUserId();
            var today = DateTime.Today;

            var tickets = await _context.Tickets
                .AsNoTracking()
                .Include(t => t.CheckIns)
                .Include(t => t.Registration).ThenInclude(r => r!.Event).ThenInclude(e => e!.Venue).ThenInclude(v => v!.Campus)
                .Include(t => t.Registration).ThenInclude(r => r!.OrderItem).ThenInclude(i => i!.TicketType)
                .Where(t => t.Registration!.Attendee!.UserId == userId)
                .OrderByDescending(t => t.IssuedAt)
                .ToListAsync();

            var filtered = tab switch
            {
                "Cancelled" => tickets.Where(t => t.TicketStatus == TicketStatus.Cancelled).ToList(),
                "Past" => tickets.Where(t => t.TicketStatus != TicketStatus.Cancelled && t.Registration!.Event!.StartDateTime.Date < today).ToList(),
                _ => tickets.Where(t => t.TicketStatus != TicketStatus.Cancelled && t.Registration!.Event!.StartDateTime.Date >= today).ToList()
            };

            ViewBag.ActiveTab = tab;
            return View(filtered);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(int eventId, int ticketTypeId)
        {
            var userId = GetCurrentUserId();

            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var attendee = await _context.Attendees.FirstOrDefaultAsync(a => a.UserId == userId);
            if (attendee == null)
            {
                return Fail(eventId, "Only student accounts can book a boarding pass.");
            }

            var ev = await _context.Events
                .Include(e => e.TicketTypes)
                .FirstOrDefaultAsync(e => e.EventId == eventId && e.EventStatus == EventStatus.Published);

            if (ev == null)
            {
                TempData["Error"] = "Event not found or is no longer published.";
                return RedirectToAction("Index", "Events");
            }

            if (DateTime.Now > ev.RegistrationDeadline)
            {
                return Fail(eventId, "Registration for this event has closed.");
            }

            var tier = ev.TicketTypes.FirstOrDefault(t => t.TicketTypeId == ticketTypeId);
            if (tier == null)
            {
                return Fail(eventId, "Selected ticket tier is invalid.");
            }

            var alreadyBooked = await _context.Registrations.AnyAsync(r =>
                r.EventId == eventId &&
                r.StudentNumber == attendee.StudentNumber &&
                r.RegistrationStatus != RegistrationStatus.Cancelled);

            if (alreadyBooked)
            {
                return Fail(eventId, "You already have an active boarding pass for this event.");
            }

            var booked = await _context.Registrations.CountAsync(r =>
                r.OrderItem!.TicketTypeId == ticketTypeId &&
                r.RegistrationStatus != RegistrationStatus.Cancelled);

            var seat = await _context.EventSeats.FirstOrDefaultAsync(s =>
                s.TicketTypeId == ticketTypeId &&
                s.AvailabilityStatus == SeatAvailability.Available);

            if (booked >= tier.QuantityTotal || seat == null)
            {
                return Fail(eventId, "No seats remaining for this ticket tier.");
            }

            var code = await GenerateUniqueReferenceCodeAsync();

            // Paid tiers are confirmed immediately (payment is not collected in the app yet).
            var order = new Order
            {
                StudentNumber = attendee.StudentNumber,
                EventId = eventId,
                OrderReferenceCode = code,
                OrderAmount = tier.Price,
                PaymentDueAt = DateTime.UtcNow,
                OrderStatus = OrderStatus.Confirmed
            };

            var item = new OrderItem { Order = order, TicketTypeId = ticketTypeId, Quantity = 1, UnitPrice = tier.Price };

            var registration = new Registration
            {
                OrderItem = item,
                EventId = eventId,
                StudentNumber = attendee.StudentNumber,
                EventSeat = seat,
                RegistrationStatus = RegistrationStatus.Confirmed,
                Ticket = new Ticket { TicketCode = code, QrCodeToken = Guid.NewGuid().ToString("N") }
            };

            seat.AvailabilityStatus = SeatAvailability.Occupied;
            _context.Registrations.Add(registration);

            try
            {
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (DbUpdateException)
            {
                return Fail(eventId, "That seat was just taken. Please try again.");
            }

            TempData["Success"] = $"Seat locked! Reference Code: {code}";
            return RedirectToAction(nameof(MyTickets));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = GetCurrentUserId();

            var registration = await _context.Registrations
                .Include(r => r.Ticket)
                .Include(r => r.EventSeat)
                .Include(r => r.OrderItem).ThenInclude(i => i!.Order)
                .FirstOrDefaultAsync(r => r.Ticket!.TicketId == id && r.Attendee!.UserId == userId);

            if (registration?.Ticket == null)
            {
                return NotFound();
            }

            if (registration.Ticket.TicketStatus == TicketStatus.Used)
            {
                TempData["Error"] = "Checked-in boarding passes cannot be cancelled.";
                return RedirectToAction(nameof(MyTickets));
            }

            if (registration.Ticket.TicketStatus == TicketStatus.Cancelled)
            {
                TempData["Error"] = "This boarding pass is already cancelled.";
                return RedirectToAction(nameof(MyTickets), new { tab = "Cancelled" });
            }

            Booking.Release(registration);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Boarding pass {registration.Ticket.TicketCode} has been cancelled and your seat was released.";
            return RedirectToAction(nameof(MyTickets));
        }

        private IActionResult Fail(int eventId, string message)
        {
            TempData["Error"] = message;
            return RedirectToAction("Details", "Events", new { id = eventId });
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        private async Task<string> GenerateUniqueReferenceCodeAsync()
        {
            for (int attempt = 0; attempt < 10; attempt++)
            {
                var code = $"TXK-{DateTime.UtcNow.Year}-{Random.Shared.Next(10000, 99999)}";
                if (!await _context.Orders.AnyAsync(o => o.OrderReferenceCode == code))
                {
                    return code;
                }
            }

            return $"TXK-{DateTime.UtcNow.Year}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        }
    }
}
