using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TixKo.Services;
using TixKo.ViewModels.Booking;

namespace TixKo.Controllers
{
    [Authorize(Roles = "Student")]
    public class TicketsController : Controller
    {
        private readonly IBookingService _bookingService;

        public TicketsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public async Task<IActionResult> MyTickets(string tab = "Upcoming", CancellationToken cancellationToken = default)
        {
            var normalizedTab = tab is "Upcoming" or "Past" or "Cancelled" ? tab : "Upcoming";
            var userId = GetCurrentUserId();

            var wallet = await _bookingService.GetStudentWalletAsync(userId, normalizedTab, cancellationToken);
            ViewBag.ActiveTab = normalizedTab;
            ViewBag.StudentNumber = wallet.StudentNumber;
            ViewBag.AllTickets = wallet.AllTickets;

            return View(wallet.FilteredTickets);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var userId = GetCurrentUserId();
            var ticket = await _bookingService.GetStudentTicketDetailsAsync(userId, id, cancellationToken);

            if (ticket == null)
            {
                return NotFound();
            }

            return View(ticket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(BookTicketViewModel request, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Invalid booking request.";

                TempData["Error"] = firstError;

                return request.EventId > 0
                    ? RedirectToAction("Details", "Events", new { id = request.EventId })
                    : RedirectToAction("Index", "Events");
            }

            var result = await _bookingService.BookAsync(GetCurrentUserId(), request, cancellationToken);

            if (!result.Succeeded)
            {
                TempData["Error"] = result.Message;
                return RedirectToAction("Details", "Events", new { id = request.EventId });
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(MyTickets));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                TempData["Error"] = "Invalid boarding pass identifier.";
                return RedirectToAction(nameof(MyTickets));
            }

            var result = await _bookingService.CancelByStudentAsync(GetCurrentUserId(), id, cancellationToken);

            if (!result.Succeeded)
            {
                TempData["Error"] = result.Message;
            }
            else
            {
                TempData["Success"] = result.Message;
            }

            return RedirectToAction(nameof(MyTickets));
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }
    }
}
