using Microsoft.EntityFrameworkCore;
using TixKo.Data;
using TixKo.Models;

namespace TixKo.Services;

public static class Booking
{
    // Needs Ticket, EventSeat and OrderItem.Order loaded and tracked.
    public static void Release(Registration registration)
    {
        registration.RegistrationStatus = RegistrationStatus.Cancelled;
        registration.CancelledAt = DateTime.UtcNow;

        if (registration.Ticket != null)
        {
            registration.Ticket.TicketStatus = TicketStatus.Cancelled;
            registration.Ticket.CancelledAt = DateTime.UtcNow;
        }

        if (registration.EventSeat != null)
        {
            registration.EventSeat.AvailabilityStatus = SeatAvailability.Available;
            registration.EventSeat.ReservedUntil = null;
        }

        // Every order made by this app holds exactly one registration.
        if (registration.OrderItem?.Order != null)
        {
            registration.OrderItem.Order.OrderStatus = OrderStatus.Cancelled;
        }
    }

    // Keeps a saved ticket tier's EventSeat rows in step with QuantityTotal.
    public static async Task SyncSeatsAsync(ApplicationDbContext db, int venueId, TicketType tier)
    {
        var current = await db.EventSeats
            .Where(s => s.TicketTypeId == tier.TicketTypeId)
            .ToListAsync();

        var missing = tier.QuantityTotal - current.Count;

        if (missing > 0)
        {
            var takenSeatIds = await db.EventSeats
                .Where(s => s.EventId == tier.EventId)
                .Select(s => s.SeatId)
                .ToListAsync();

            var freeSeats = await db.Seats
                .Where(s => s.VenueId == venueId && !takenSeatIds.Contains(s.SeatId))
                .OrderBy(s => s.SeatId)
                .Take(missing)
                .ToListAsync();

            var numbers = await db.Seats
                .Where(s => s.VenueId == venueId && s.Section == "GA" && s.RowLabel == "A")
                .Select(s => s.SeatNumber)
                .ToListAsync();

            var last = numbers.Select(n => int.TryParse(n, out var value) ? value : 0).DefaultIfEmpty(0).Max();

            while (freeSeats.Count < missing)
            {
                var seat = new Seat { VenueId = venueId, Section = "GA", RowLabel = "A", SeatNumber = (++last).ToString() };
                db.Seats.Add(seat);
                freeSeats.Add(seat);
            }

            foreach (var seat in freeSeats)
            {
                db.EventSeats.Add(new EventSeat { EventId = tier.EventId, TicketTypeId = tier.TicketTypeId, Seat = seat });
            }
        }
        else if (missing < 0)
        {
            // Seats that have any booking history must stay (foreign key).
            var usedIds = await db.Registrations
                .Where(r => r.EventId == tier.EventId)
                .Select(r => r.EventSeatId)
                .ToListAsync();

            db.EventSeats.RemoveRange(current.Where(s => !usedIds.Contains(s.EventSeatId)).Take(-missing));
        }

        await db.SaveChangesAsync();
    }
}
