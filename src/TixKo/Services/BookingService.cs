using Microsoft.EntityFrameworkCore;
using System.Data;
using TixKo.Data;
using TixKo.Models;
using TixKo.ViewModels.Booking;

namespace TixKo.Services;

public record BookingOperationResult(bool Succeeded, string Message, Ticket? Ticket = null);

public interface IBookingService
{
    Task<BookingOperationResult> BookAsync(string userId, BookTicketViewModel request, CancellationToken cancellationToken = default);
    Task<BookingOperationResult> CancelByStudentAsync(string userId, int ticketId, CancellationToken cancellationToken = default);
    Task<BookingOperationResult> CancelByOrganizerAsync(int organizerId, int registrationId, CancellationToken cancellationToken = default);
    Task<List<Ticket>> GetStudentTicketsAsync(string userId, string tab = "Upcoming", CancellationToken cancellationToken = default);
    Task<Ticket?> GetStudentTicketDetailsAsync(string userId, int ticketId, CancellationToken cancellationToken = default);
}

public class BookingService : IBookingService
{
    private readonly ApplicationDbContext _context;

    public BookingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<BookingOperationResult> BookAsync(
        string userId,
        BookTicketViewModel request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return new BookingOperationResult(false, "You must be signed in to book a boarding pass.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        var attendee = await _context.Attendees
            .FirstOrDefaultAsync(a => a.UserId == userId, cancellationToken);

        if (attendee == null)
        {
            return new BookingOperationResult(false, "Only registered student accounts can book a boarding pass.");
        }

        var ev = await _context.Events
            .Include(e => e.TicketTypes)
            .FirstOrDefaultAsync(e => e.EventId == request.EventId, cancellationToken);

        if (ev == null || ev.EventStatus != EventStatus.Published)
        {
            return new BookingOperationResult(false, "This event is not available for booking.");
        }

        var nowLocal = DateTime.Now;
        if (nowLocal > ev.RegistrationDeadline)
        {
            return new BookingOperationResult(false, "Registration for this event has already closed.");
        }

        if (nowLocal >= ev.EndDateTime)
        {
            return new BookingOperationResult(false, "This event has already ended.");
        }

        var tier = ev.TicketTypes.FirstOrDefault(t => t.TicketTypeId == request.TicketTypeId);
        if (tier == null)
        {
            return new BookingOperationResult(false, "Selected ticket tier does not belong to this event.");
        }

        var alreadyBooked = await _context.Registrations.AnyAsync(r =>
            r.EventId == request.EventId &&
            r.StudentNumber == attendee.StudentNumber &&
            r.RegistrationStatus != RegistrationStatus.Cancelled, cancellationToken);

        if (alreadyBooked)
        {
            return new BookingOperationResult(false, "You already have an active boarding pass for this event.");
        }

        var activeTierCount = await _context.Registrations.CountAsync(r =>
            r.OrderItem!.TicketTypeId == request.TicketTypeId &&
            r.RegistrationStatus != RegistrationStatus.Cancelled, cancellationToken);

        var availableSeat = await _context.EventSeats
            .Where(s =>
                s.EventId == request.EventId &&
                s.TicketTypeId == request.TicketTypeId &&
                s.AvailabilityStatus == SeatAvailability.Available)
            .OrderBy(s => s.EventSeatId)
            .FirstOrDefaultAsync(cancellationToken);

        if (activeTierCount >= tier.QuantityTotal || availableSeat == null)
        {
            return new BookingOperationResult(false, "No seats remaining for this ticket tier.");
        }

        var code = await GenerateUniqueReferenceCodeAsync(cancellationToken);

        var order = new Order
        {
            StudentNumber = attendee.StudentNumber,
            EventId = request.EventId,
            OrderReferenceCode = code,
            OrderAmount = tier.Price * request.Quantity,
            PaymentDueAt = DateTime.UtcNow,
            OrderStatus = OrderStatus.Confirmed
        };

        var orderItem = new OrderItem
        {
            Order = order,
            TicketTypeId = tier.TicketTypeId,
            Quantity = request.Quantity,
            UnitPrice = tier.Price
        };

        var ticket = new Ticket
        {
            TicketCode = code,
            QrCodeToken = Guid.NewGuid().ToString("N"),
            TicketStatus = TicketStatus.Valid,
            IssuedAt = DateTime.UtcNow
        };

        var registration = new Registration
        {
            OrderItem = orderItem,
            EventId = request.EventId,
            StudentNumber = attendee.StudentNumber,
            EventSeat = availableSeat,
            RegistrationDate = DateTime.UtcNow,
            RegistrationStatus = RegistrationStatus.Confirmed,
            Ticket = ticket
        };

        availableSeat.AvailabilityStatus = SeatAvailability.Occupied;
        availableSeat.ReservedUntil = null;
        _context.Registrations.Add(registration);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new BookingOperationResult(false, "That seat was just claimed by another student. Please try again.");
        }

        return new BookingOperationResult(true, $"Seat locked! Reference Code: {code}", ticket);
    }

    public async Task<BookingOperationResult> CancelByStudentAsync(
        string userId,
        int ticketId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId) || ticketId <= 0)
        {
            return new BookingOperationResult(false, "Invalid boarding pass request.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        var registration = await _context.Registrations
            .Include(r => r.Event)
            .Include(r => r.Ticket)
            .Include(r => r.EventSeat)
            .Include(r => r.OrderItem).ThenInclude(i => i!.Order)
            .FirstOrDefaultAsync(r =>
                r.Ticket != null &&
                r.Ticket.TicketId == ticketId &&
                r.Attendee!.UserId == userId, cancellationToken);

        if (registration?.Ticket == null)
        {
            return new BookingOperationResult(false, "Boarding pass not found.");
        }

        if (registration.Ticket.TicketStatus == TicketStatus.Used)
        {
            return new BookingOperationResult(false, "Checked-in boarding passes cannot be cancelled.");
        }

        if (registration.Ticket.TicketStatus == TicketStatus.Cancelled ||
            registration.RegistrationStatus == RegistrationStatus.Cancelled)
        {
            return new BookingOperationResult(false, "This boarding pass is already cancelled.");
        }

        if (registration.Event != null && DateTime.Now >= registration.Event.StartDateTime)
        {
            return new BookingOperationResult(false, "Boarding passes cannot be cancelled once the event has started.");
        }

        Booking.Release(registration);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new BookingOperationResult(false, "Unable to cancel this boarding pass right now. Please try again.");
        }

        return new BookingOperationResult(
            true,
            $"Boarding pass {registration.Ticket.TicketCode} has been cancelled and your seat was released.",
            registration.Ticket);
    }

    public async Task<BookingOperationResult> CancelByOrganizerAsync(
        int organizerId,
        int registrationId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        var registration = await _context.Registrations
            .Include(r => r.Event)
            .Include(r => r.Ticket)
            .Include(r => r.EventSeat)
            .Include(r => r.OrderItem).ThenInclude(i => i!.Order)
            .FirstOrDefaultAsync(r =>
                r.RegistrationId == registrationId &&
                r.Event != null &&
                r.Event.OrganizerId == organizerId, cancellationToken);

        if (registration == null)
        {
            return new BookingOperationResult(false, "Booking record not found under your events.");
        }

        if (registration.Ticket?.TicketStatus == TicketStatus.Used)
        {
            return new BookingOperationResult(false, "Checked-in passengers cannot be cancelled.");
        }

        if (registration.RegistrationStatus == RegistrationStatus.Cancelled)
        {
            return new BookingOperationResult(false, "This booking is already cancelled.");
        }

        Booking.Release(registration);
        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new BookingOperationResult(
            true,
            $"Reservation {registration.Ticket?.TicketCode ?? $"#{registrationId}"} has been cancelled and the seat was released.");
    }

    public async Task<List<Ticket>> GetStudentTicketsAsync(
        string userId,
        string tab = "Upcoming",
        CancellationToken cancellationToken = default)
    {
        var today = DateTime.Today;

        var tickets = await _context.Tickets
            .AsNoTracking()
            .Include(t => t.CheckIns)
            .Include(t => t.Registration).ThenInclude(r => r!.EventSeat).ThenInclude(es => es!.Seat)
            .Include(t => t.Registration).ThenInclude(r => r!.Event).ThenInclude(e => e!.Venue).ThenInclude(v => v!.Campus)
            .Include(t => t.Registration).ThenInclude(r => r!.OrderItem).ThenInclude(i => i!.TicketType)
            .Where(t => t.Registration!.Attendee!.UserId == userId)
            .OrderByDescending(t => t.IssuedAt)
            .ToListAsync(cancellationToken);

        return tab switch
        {
            "Cancelled" => tickets.Where(t => t.TicketStatus == TicketStatus.Cancelled).ToList(),
            "Past" => tickets.Where(t =>
                t.TicketStatus != TicketStatus.Cancelled &&
                t.Registration!.Event!.StartDateTime.Date < today).ToList(),
            _ => tickets.Where(t =>
                t.TicketStatus != TicketStatus.Cancelled &&
                t.Registration!.Event!.StartDateTime.Date >= today).ToList()
        };
    }

    public async Task<Ticket?> GetStudentTicketDetailsAsync(
        string userId,
        int ticketId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Tickets
            .AsNoTracking()
            .Include(t => t.CheckIns)
            .Include(t => t.Registration).ThenInclude(r => r!.Attendee)
            .Include(t => t.Registration).ThenInclude(r => r!.EventSeat).ThenInclude(es => es!.Seat)
            .Include(t => t.Registration).ThenInclude(r => r!.Event).ThenInclude(e => e!.Venue).ThenInclude(v => v!.Campus)
            .Include(t => t.Registration).ThenInclude(r => r!.OrderItem).ThenInclude(i => i!.TicketType)
            .Include(t => t.Registration).ThenInclude(r => r!.OrderItem).ThenInclude(i => i!.Order)
            .FirstOrDefaultAsync(t =>
                t.TicketId == ticketId &&
                t.Registration!.Attendee!.UserId == userId, cancellationToken);
    }

    private async Task<string> GenerateUniqueReferenceCodeAsync(CancellationToken cancellationToken)
    {
        for (int attempt = 0; attempt < 10; attempt++)
        {
            var code = $"TXK-{DateTime.UtcNow.Year}-{Random.Shared.Next(10000, 99999)}";
            if (!await _context.Orders.AnyAsync(o => o.OrderReferenceCode == code, cancellationToken))
            {
                return code;
            }
        }

        return $"TXK-{DateTime.UtcNow.Year}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
    }
}
