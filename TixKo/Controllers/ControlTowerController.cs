using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TixKo.Data;
using TixKo.Models;
using TixKo.Services;
using TixKo.ViewModels;

namespace TixKo.Controllers
{
    [Authorize(Roles = "Organizer")]
    public class ControlTowerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ControlTowerController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? manifestSearch)
        {
            var organizerId = await GetOrganizerIdAsync();
            if (organizerId == null) return Forbid();

            var events = await _context.Events
                .AsNoTracking()
                .Include(e => e.Venue).ThenInclude(v => v!.Campus)
                .Include(e => e.TicketTypes)
                .Include(e => e.Registrations).ThenInclude(r => r.Attendee)
                .Include(e => e.Registrations).ThenInclude(r => r.Ticket)
                .Include(e => e.Registrations).ThenInclude(r => r.OrderItem).ThenInclude(i => i!.TicketType)
                .Where(e => e.OrganizerId == organizerId)
                .OrderBy(e => e.StartDateTime)
                .ToListAsync();

            ViewBag.ManifestSearch = manifestSearch?.Trim();

            return View(events);
        }

        [HttpGet]
        public async Task<IActionResult> CreateEvent()
        {
            var start = DateTime.Today.AddDays(7).AddHours(9);

            await PopulateListsAsync();
            return View(new EventFormViewModel
            {
                StartDateTime = start,
                EndDateTime = start.AddHours(4),
                RegistrationDeadline = start.AddDays(-1),
                Tiers = { new TicketTierInput { TicketTier = "General Admission", QuantityTotal = 100 } }
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEvent(EventFormViewModel model)
        {
            var organizerId = await GetOrganizerIdAsync();
            if (organizerId == null) return Forbid();

            ValidateSchedule(model);

            if (model.Tiers.Count != 1)
            {
                ModelState.AddModelError(string.Empty, "An initial ticket tier is required.");
            }

            if (!ModelState.IsValid)
            {
                await PopulateListsAsync();
                return View(model);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            var ev = new Event { OrganizerId = organizerId.Value, EventStatus = EventStatus.Draft };
            Apply(model, ev);

            var input = model.Tiers[0];
            var tier = new TicketType
            {
                TicketTier = input.TicketTier.Trim(),
                TicketTierDescription = input.TicketTierDescription?.Trim(),
                Price = input.Price,
                QuantityTotal = input.QuantityTotal
            };
            ev.TicketTypes.Add(tier);
            ev.Capacity = tier.QuantityTotal;

            _context.Events.Add(ev);
            await _context.SaveChangesAsync();
            await Booking.SyncSeatsAsync(_context, ev.VenueId, tier);
            await transaction.CommitAsync();

            TempData["Success"] = "Draft event created. Review tiers and click Publish when ready.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> EditEvent(int id)
        {
            var ev = await FindOwnEventAsync(id);
            if (ev == null) return NotFound();

            if (ev.EventStatus == EventStatus.Cancelled)
            {
                TempData["Error"] = "Cancelled events cannot be edited.";
                return RedirectToAction(nameof(Index));
            }

            await PopulateListsAsync();
            return View(new EventFormViewModel
            {
                EventId = ev.EventId,
                EventName = ev.EventName,
                EventDescription = ev.EventDescription,
                EligibilityDescription = ev.EligibilityDescription,
                CategoryId = ev.CategoryId,
                VenueId = ev.VenueId,
                StartDateTime = ev.StartDateTime,
                EndDateTime = ev.EndDateTime,
                RegistrationDeadline = ev.RegistrationDeadline,
                Tiers = ev.TicketTypes.OrderBy(t => t.TicketTypeId).Select(t => new TicketTierInput
                {
                    TicketTypeId = t.TicketTypeId,
                    TicketTier = t.TicketTier,
                    TicketTierDescription = t.TicketTierDescription,
                    Price = t.Price,
                    QuantityTotal = t.QuantityTotal
                }).ToList()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEvent(int id, EventFormViewModel model)
        {
            var ev = await FindOwnEventAsync(id);
            if (ev == null) return NotFound();

            if (ev.EventStatus == EventStatus.Cancelled)
            {
                TempData["Error"] = "Cancelled events cannot be edited.";
                return RedirectToAction(nameof(Index));
            }

            if (model.EventId != id) return BadRequest();

            ValidateSchedule(model);

            // New tiers arrive with TicketTypeId 0; missing ones were removed.
            var keptIds = model.Tiers.Where(t => t.TicketTypeId != 0).Select(t => t.TicketTypeId).ToList();
            var removed = ev.TicketTypes.Where(t => !keptIds.Contains(t.TicketTypeId)).ToList();
            var removedIds = removed.Select(t => t.TicketTypeId).ToList();

            if (model.Tiers.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Keep at least one ticket tier.");
            }

            if (keptIds.Distinct().Count() != keptIds.Count ||
                keptIds.Any(k => ev.TicketTypes.All(t => t.TicketTypeId != k)))
            {
                ModelState.AddModelError(string.Empty, "An invalid ticket tier was submitted.");
            }

            foreach (var input in model.Tiers.Where(t => t.TicketTypeId != 0))
            {
                var active = await _context.Registrations.CountAsync(r =>
                    r.OrderItem!.TicketTypeId == input.TicketTypeId &&
                    r.RegistrationStatus != RegistrationStatus.Cancelled);

                if (input.QuantityTotal < active)
                {
                    ModelState.AddModelError(string.Empty,
                        $"'{input.TicketTier}' cannot have fewer than {active} seats because those are already reserved.");
                }
            }

            foreach (var tier in removed)
            {
                // Booking history (even cancelled) still points at the tier.
                if (await _context.OrderItems.AnyAsync(i => i.TicketTypeId == tier.TicketTypeId))
                {
                    ModelState.AddModelError(string.Empty,
                        $"'{tier.TicketTier}' has booking history and cannot be removed.");

                    model.Tiers.Add(new TicketTierInput
                    {
                        TicketTypeId = tier.TicketTypeId,
                        TicketTier = tier.TicketTier,
                        TicketTierDescription = tier.TicketTierDescription,
                        Price = tier.Price,
                        QuantityTotal = tier.QuantityTotal
                    });
                }
            }

            var venueChanged = model.VenueId != ev.VenueId;
            if (venueChanged && await _context.Registrations.AnyAsync(r => r.EventId == id))
            {
                ModelState.AddModelError(nameof(model.VenueId), "The venue cannot change once someone has booked.");
            }

            if (!ModelState.IsValid)
            {
                await PopulateListsAsync();
                return View(model);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            // Free the seats first so kept or new tiers can reuse them.
            var staleSeats = await _context.EventSeats
                .Where(s => s.EventId == id && (venueChanged || removedIds.Contains(s.TicketTypeId)))
                .ToListAsync();
            _context.EventSeats.RemoveRange(staleSeats);

            foreach (var tier in removed)
            {
                ev.TicketTypes.Remove(tier);
                _context.TicketTypes.Remove(tier);
            }

            Apply(model, ev);

            foreach (var input in model.Tiers)
            {
                TicketType tier;
                if (input.TicketTypeId == 0)
                {
                    tier = new TicketType { EventId = id };
                    ev.TicketTypes.Add(tier);
                }
                else
                {
                    tier = ev.TicketTypes.First(t => t.TicketTypeId == input.TicketTypeId);
                }

                tier.TicketTier = input.TicketTier.Trim();
                tier.TicketTierDescription = input.TicketTierDescription?.Trim();
                tier.Price = input.Price;
                tier.QuantityTotal = input.QuantityTotal;
            }

            ev.Capacity = model.Tiers.Sum(t => t.QuantityTotal);
            await _context.SaveChangesAsync();

            foreach (var tier in ev.TicketTypes.ToList())
            {
                await Booking.SyncSeatsAsync(_context, ev.VenueId, tier);
            }

            await transaction.CommitAsync();

            TempData["Success"] = $"'{ev.EventName}' and its ticket tiers have been updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Publish(int id)
        {
            var ev = await FindOwnEventAsync(id);
            if (ev == null) return NotFound();

            if (ev.EventStatus != EventStatus.Draft)
            {
                TempData["Error"] = "Only draft events can be published.";
                return RedirectToAction(nameof(Index));
            }

            if (!ev.TicketTypes.Any(t => t.QuantityTotal > 0))
            {
                TempData["Error"] = "Add at least one ticket tier with seats before publishing.";
                return RedirectToAction(nameof(Index));
            }

            ev.EventStatus = EventStatus.Published;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"'{ev.EventName}' is now live on the Departure Board.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelEvent(int id)
        {
            var ev = await FindOwnEventAsync(id);
            if (ev == null) return NotFound();

            var registrations = await _context.Registrations
                .Include(r => r.Ticket)
                .Include(r => r.EventSeat)
                .Include(r => r.OrderItem).ThenInclude(i => i!.Order)
                .Where(r => r.EventId == id && r.RegistrationStatus != RegistrationStatus.Cancelled)
                .ToListAsync();

            ev.EventStatus = EventStatus.Cancelled;

            foreach (var registration in registrations.Where(r => r.Ticket?.TicketStatus != TicketStatus.Used))
            {
                Booking.Release(registration);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = $"'{ev.EventName}' and its active reservations have been cancelled.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckIn(int ticketId)
        {
            var organizerId = await GetOrganizerIdAsync();
            if (organizerId == null) return Forbid();

            var ticket = await _context.Tickets
                .Include(t => t.Registration)
                .FirstOrDefaultAsync(t =>
                    t.TicketId == ticketId &&
                    t.Registration!.Event!.OrganizerId == organizerId);

            if (ticket == null) return NotFound();

            return await ScanAsync(ticket, organizerId.Value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickCheckIn(string referenceCode)
        {
            if (string.IsNullOrWhiteSpace(referenceCode))
            {
                TempData["Error"] = "Enter a boarding pass reference code to check in.";
                return RedirectToAction(nameof(Index));
            }

            var organizerId = await GetOrganizerIdAsync();
            if (organizerId == null) return Forbid();

            var code = referenceCode.Trim().ToUpperInvariant();

            var ticket = await _context.Tickets
                .Include(t => t.Registration)
                .FirstOrDefaultAsync(t =>
                    t.TicketCode == code &&
                    t.Registration!.Event!.OrganizerId == organizerId);

            if (ticket == null)
            {
                _context.CheckIns.Add(new Models.CheckIn { ScannedById = organizerId.Value, ScanResult = ScanResult.Invalid });
                await _context.SaveChangesAsync();

                TempData["Error"] = $"No boarding pass found with reference code '{code}' under your events.";
                return RedirectToAction(nameof(Index));
            }

            return await ScanAsync(ticket, organizerId.Value);
        }

        private async Task<IActionResult> ScanAsync(Ticket ticket, int organizerId)
        {
            var result = ticket.TicketStatus switch
            {
                TicketStatus.Valid => ScanResult.Success,
                TicketStatus.Used => ScanResult.Duplicate,
                _ => ScanResult.Invalid
            };

            _context.CheckIns.Add(new Models.CheckIn { TicketId = ticket.TicketId, ScannedById = organizerId, ScanResult = result });

            if (result == ScanResult.Success)
            {
                ticket.TicketStatus = TicketStatus.Used;
                TempData["Success"] = $"Checked in {ticket.TicketCode}.";
            }
            else
            {
                TempData["Error"] = result == ScanResult.Duplicate
                    ? $"{ticket.TicketCode} is already checked in."
                    : "Cannot check in a cancelled boarding pass.";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private void ValidateSchedule(EventFormViewModel model)
        {
            if (model.StartDateTime < DateTime.Now)
            {
                ModelState.AddModelError(nameof(model.StartDateTime), "The event cannot start in the past.");
            }

            if (model.EndDateTime <= model.StartDateTime)
            {
                ModelState.AddModelError(nameof(model.EndDateTime), "The end must be after the start.");
            }

            if (model.RegistrationDeadline > model.StartDateTime)
            {
                ModelState.AddModelError(nameof(model.RegistrationDeadline), "Registration must close before the event starts.");
            }
        }

        private static void Apply(EventFormViewModel model, Event ev)
        {
            ev.EventName = model.EventName.Trim();
            ev.EventDescription = model.EventDescription.Trim();
            ev.EligibilityDescription = model.EligibilityDescription?.Trim();
            ev.CategoryId = model.CategoryId;
            ev.VenueId = model.VenueId;
            ev.StartDateTime = model.StartDateTime;
            ev.EndDateTime = model.EndDateTime;
            ev.RegistrationDeadline = model.RegistrationDeadline;
        }

        private async Task<Event?> FindOwnEventAsync(int id)
        {
            var organizerId = await GetOrganizerIdAsync();

            return await _context.Events
                .Include(e => e.TicketTypes)
                .FirstOrDefaultAsync(e => e.EventId == id && e.OrganizerId == organizerId);
        }

        private async Task PopulateListsAsync()
        {
            var categories = await _context.Categories.AsNoTracking().OrderBy(c => c.CategoryName).ToListAsync();
            var venues = await _context.Venues.AsNoTracking().Include(v => v.Campus).OrderBy(v => v.VenueName).ToListAsync();

            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName");
            ViewBag.Venues = new SelectList(
                venues.Select(v => new { v.VenueId, Label = $"{v.VenueName} ({v.Campus?.CampusName})" }),
                "VenueId",
                "Label");
        }

        private async Task<int?> GetOrganizerIdAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return await _context.Organizers
                .Where(o => o.UserId == userId)
                .Select(o => (int?)o.OrganizerId)
                .FirstOrDefaultAsync();
        }
    }
}
