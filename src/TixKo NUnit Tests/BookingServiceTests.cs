// TC-09 to TC-11

using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using TixKo.Models;
using TixKo.Services;
using TixKo.ViewModels.Booking;

namespace TixKo.Tests;

[TestFixture]
public class BookingServiceTests
{
    private SqliteTestDb _db = null!;
    private BookingService _bookingService = null!;
    private Event _event = null!;
    private TicketType _tier = null!;

    [SetUp]
    public async Task SetUp()
    {
        _db = new SqliteTestDb();
        _bookingService = new BookingService(_db.Context);

        var campus = new Campus { CampusId = 1, CampusName = "Sta. Mesa" };
        var category = new Category { CategoryId = 1, CategoryName = "Workshop" };
        var orgUser = new ApplicationUser { Id = "org-user-1", UserName = "org@pup.edu.ph", Email = "org@pup.edu.ph" };
        var student1 = new ApplicationUser { Id = "stu-1", UserName = "s1@pup.edu.ph", Email = "s1@pup.edu.ph" };
        var student2 = new ApplicationUser { Id = "stu-2", UserName = "s2@pup.edu.ph", Email = "s2@pup.edu.ph" };

        _db.Context.Campuses.Add(campus);
        _db.Context.Categories.Add(category);
        _db.Context.Users.AddRange(orgUser, student1, student2);
        await _db.Context.SaveChangesAsync();

        var venue = new Venue { VenueId = 1, VenueName = "Lab 1", CampusId = campus.CampusId };
        var organizer = new Organizer
        {
            OrganizerId = 1,
            UserId = orgUser.Id,
            OrganizerName = "Org",
            College = "CCIS",
            CampusId = campus.CampusId
        };

        _db.Context.Venues.Add(venue);
        _db.Context.Organizers.Add(organizer);
        await _db.Context.SaveChangesAsync();

        _db.Context.Attendees.AddRange(
            new Attendee
            {
                StudentNumber = "2023-00101-MN-0",
                UserId = student1.Id,
                CampusId = campus.CampusId,
                FirstName = "Student",
                LastName = "One",
                PupEmail = "s1@pup.edu.ph",
                Program = "BSIT",
                YearLevel = 2,
                Block = "1"
            },
            new Attendee
            {
                StudentNumber = "2023-00102-MN-0",
                UserId = student2.Id,
                CampusId = campus.CampusId,
                FirstName = "Student",
                LastName = "Two",
                PupEmail = "s2@pup.edu.ph",
                Program = "BSIT",
                YearLevel = 2,
                Block = "1"
            });
        await _db.Context.SaveChangesAsync();

        var start = DateTime.Now.AddDays(2);
        _event = new Event
        {
            OrganizerId = organizer.OrganizerId,
            VenueId = venue.VenueId,
            CategoryId = category.CategoryId,
            EventName = "NUnit Workshop",
            EventDescription = "Testing session",
            StartDateTime = start,
            EndDateTime = start.AddHours(3),
            RegistrationDeadline = start.AddDays(-1),
            EventStatus = EventStatus.Published,
            Capacity = 1
        };

        _tier = new TicketType
        {
            Event = _event,
            TicketTier = "Standard",
            Price = 0m,
            QuantityTotal = 1
        };
        _event.TicketTypes.Add(_tier);

        _db.Context.Events.Add(_event);
        await _db.Context.SaveChangesAsync();
        await Booking.SyncSeatsAsync(_db.Context, venue.VenueId, _tier);
    }

    [TearDown]
    public void TearDown()
    {
        _db.Dispose();
        _db = null!;
        _bookingService = null!;
        _event = null!;
        _tier = null!;
    }

    [Test]
    public async Task TC09_BookAsync_WhenSlotsAvailable_BooksTicketAndGeneratesUniqueCode()
    {
        var result = await _bookingService.BookAsync(
            "stu-1",
            new BookTicketViewModel
            {
                EventId = _event.EventId,
                TicketTypeId = _tier.TicketTypeId,
                Quantity = 1
            });

        Assert.That(result.Succeeded, Is.True);
        Assert.That(result.Ticket, Is.Not.Null);
        Assert.That(result.Ticket!.TicketCode, Does.StartWith("TXK-"));

        var remainingAvailableSeats = await _db.Context.EventSeats
            .CountAsync(s => s.EventId == _event.EventId && s.AvailabilityStatus == SeatAvailability.Available);
        Assert.That(remainingAvailableSeats, Is.EqualTo(0));
    }

    [Test]
    public async Task TC10_BookAsync_WhenZeroSlotsRemain_RejectsBookingAndPreventsOverbooking()
    {
        await _bookingService.BookAsync(
            "stu-1",
            new BookTicketViewModel
            {
                EventId = _event.EventId,
                TicketTypeId = _tier.TicketTypeId,
                Quantity = 1
            });

        var secondAttempt = await _bookingService.BookAsync(
            "stu-2",
            new BookTicketViewModel
            {
                EventId = _event.EventId,
                TicketTypeId = _tier.TicketTypeId,
                Quantity = 1
            });

        Assert.That(secondAttempt.Succeeded, Is.False);
        Assert.That(secondAttempt.Message, Does.Contain("No seats remaining"));

        var activeRegistrations = await _db.Context.Registrations
            .CountAsync(r => r.EventId == _event.EventId && r.RegistrationStatus != RegistrationStatus.Cancelled);
        Assert.That(activeRegistrations, Is.EqualTo(1));
    }

    [Test]
    public async Task TC11_CancelByStudentAsync_CancelsReservationAndRestoresAvailableSeat()
    {
        var booked = await _bookingService.BookAsync(
            "stu-1",
            new BookTicketViewModel
            {
                EventId = _event.EventId,
                TicketTypeId = _tier.TicketTypeId,
                Quantity = 1
            });

        Assert.That(booked.Ticket, Is.Not.Null);

        var cancelResult = await _bookingService.CancelByStudentAsync("stu-1", booked.Ticket!.TicketId);

        Assert.That(cancelResult.Succeeded, Is.True);

        var updatedTicket = await _db.Context.Tickets.SingleAsync(t => t.TicketId == booked.Ticket.TicketId);
        Assert.That(updatedTicket.TicketStatus, Is.EqualTo(TicketStatus.Cancelled));

        var availableSeatsAfterCancel = await _db.Context.EventSeats
            .CountAsync(s => s.EventId == _event.EventId && s.AvailabilityStatus == SeatAvailability.Available);
        Assert.That(availableSeatsAfterCancel, Is.EqualTo(1));
    }
}