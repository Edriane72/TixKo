// TC-08, TC-12, and TC-13

using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using TixKo.Controllers;
using TixKo.Models;
using TixKo.Services;
using TixKo.ViewModels;
using TixKo.ViewModels.Booking;

namespace TixKo.Tests;

[TestFixture]
public class ControlTowerLifecycleTests
{
    private SqliteTestDb _db = null!;
    private ControlTowerController _controller = null!;
    private BookingService _bookingService = null!;
    private Campus _campus = null!;
    private Category _category = null!;
    private Venue _venue = null!;
    private Organizer _organizer = null!;

    [SetUp]
    public async Task SetUp()
    {
        _db = new SqliteTestDb();

        _campus = new Campus { CampusId = 1, CampusName = "Sta. Mesa" };
        _category = new Category { CategoryId = 1, CategoryName = "Seminar" };
        var orgUser = new ApplicationUser { Id = "org-user-1", UserName = "org@pup.edu.ph", Email = "org@pup.edu.ph" };

        _db.Context.Campuses.Add(_campus);
        _db.Context.Categories.Add(_category);
        _db.Context.Users.Add(orgUser);
        await _db.Context.SaveChangesAsync();

        _venue = new Venue { VenueId = 1, VenueName = "Auditorium", CampusId = _campus.CampusId };
        _organizer = new Organizer
        {
            OrganizerId = 1,
            UserId = orgUser.Id,
            OrganizerName = "Org 1",
            College = "CBA",
            CampusId = _campus.CampusId
        };

        _db.Context.Venues.Add(_venue);
        _db.Context.Organizers.Add(_organizer);
        await _db.Context.SaveChangesAsync();

        _bookingService = new BookingService(_db.Context);
        _controller = new ControlTowerController(_db.Context)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>()),
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        new[] { new Claim(ClaimTypes.NameIdentifier, "org-user-1") },
                        "TestAuth"))
                }
            }
        };
    }

    [TearDown]
    public void TearDown()
    {
        _controller.Dispose();
        _db.Dispose();
        _db = null!;
        _controller = null!;
        _bookingService = null!;
        _campus = null!;
        _category = null!;
        _venue = null!;
        _organizer = null!;
    }

    [Test]
    public async Task TC08_CreateEventAndPublish_SetsTicketTierCapacityAndPublishedStatus()
    {
        var start = DateTime.Now.AddDays(3);
        var model = new EventFormViewModel
        {
            EventName = "Career Talk",
            EventDescription = "Industry panel",
            EligibilityDescription = "All PUP students",
            CategoryId = _category.CategoryId,
            VenueId = _venue.VenueId,
            StartDateTime = start,
            EndDateTime = start.AddHours(3),
            RegistrationDeadline = start.AddDays(-1),
            Tiers = new List<TicketTierInput>
            {
                new() { TicketTier = "General Admission", Price = 0m, QuantityTotal = 25 }
            }
        };

        var createResult = await _controller.CreateEvent(model) as RedirectToActionResult;
        Assert.That(createResult, Is.Not.Null);
        Assert.That(createResult!.ActionName, Is.EqualTo(nameof(ControlTowerController.Index)));

        var createdEvent = await _db.Context.Events
            .Include(e => e.TicketTypes)
            .SingleAsync(e => e.EventName == "Career Talk");

        Assert.That(createdEvent.EventStatus, Is.EqualTo(EventStatus.Draft));
        Assert.That(createdEvent.Capacity, Is.EqualTo(25));
        Assert.That(createdEvent.TicketTypes.Single().QuantityTotal, Is.EqualTo(25));

        var publishResult = await _controller.Publish(createdEvent.EventId) as RedirectToActionResult;
        Assert.That(publishResult, Is.Not.Null);

        var publishedEvent = await _db.Context.Events.SingleAsync(e => e.EventId == createdEvent.EventId);
        Assert.That(publishedEvent.EventStatus, Is.EqualTo(EventStatus.Published));
    }

    [Test]
    public async Task TC12_CancelEvent_UpdatesStatusToCancelledAndRejectsSubsequentBookings()
    {
        var start = DateTime.Now.AddDays(3);
        var ev = new Event
        {
            OrganizerId = _organizer.OrganizerId,
            VenueId = _venue.VenueId,
            CategoryId = _category.CategoryId,
            EventName = "Published Fest",
            EventDescription = "Campus fest",
            StartDateTime = start,
            EndDateTime = start.AddHours(4),
            RegistrationDeadline = start.AddDays(-1),
            EventStatus = EventStatus.Published,
            Capacity = 10
        };
        var tier = new TicketType { Event = ev, TicketTier = "GA", Price = 0m, QuantityTotal = 10 };
        ev.TicketTypes.Add(tier);

        var studentUser = new ApplicationUser { Id = "stu-1", UserName = "stu@pup.edu.ph", Email = "stu@pup.edu.ph" };
        _db.Context.Users.Add(studentUser);
        _db.Context.Events.Add(ev);
        await _db.Context.SaveChangesAsync();

        var attendee = new Attendee
        {
            StudentNumber = "2023-00010-MN-0",
            UserId = studentUser.Id,
            CampusId = _campus.CampusId,
            FirstName = "Ana",
            LastName = "Reyes",
            PupEmail = "stu@pup.edu.ph",
            Program = "BSIT",
            YearLevel = 2,
            Block = "1"
        };
        _db.Context.Attendees.Add(attendee);
        await _db.Context.SaveChangesAsync();
        await Booking.SyncSeatsAsync(_db.Context, _venue.VenueId, tier);

        await _controller.CancelEvent(ev.EventId);

        var cancelledEvent = await _db.Context.Events.SingleAsync(e => e.EventId == ev.EventId);
        Assert.That(cancelledEvent.EventStatus, Is.EqualTo(EventStatus.Cancelled));

        var bookingAfterCancel = await _bookingService.BookAsync(
            "stu-1",
            new BookTicketViewModel { EventId = ev.EventId, TicketTypeId = tier.TicketTypeId, Quantity = 1 });

        Assert.That(bookingAfterCancel.Succeeded, Is.False);
    }

    [Test]
    public async Task TC13_Index_ReturnsOrganizerEventsWithRegistrationsAndCapacity()
    {
        var start = DateTime.Now.AddDays(4);
        var ev = new Event
        {
            OrganizerId = _organizer.OrganizerId,
            VenueId = _venue.VenueId,
            CategoryId = _category.CategoryId,
            EventName = "Summary Event",
            EventDescription = "Test summary",
            StartDateTime = start,
            EndDateTime = start.AddHours(2),
            RegistrationDeadline = start.AddDays(-1),
            EventStatus = EventStatus.Published,
            Capacity = 50
        };

        var tier = new TicketType
        {
            Event = ev,
            TicketTier = "Standard",
            Price = 0m,
            QuantityTotal = 50
        };
        ev.TicketTypes.Add(tier);

        var studentUser = new ApplicationUser { Id = "stu-2", UserName = "leo@pup.edu.ph", Email = "leo@pup.edu.ph" };
        _db.Context.Users.Add(studentUser);
        _db.Context.Events.Add(ev);
        await _db.Context.SaveChangesAsync();

        var attendee = new Attendee
        {
            StudentNumber = "2023-00020-MN-0",
            UserId = studentUser.Id,
            CampusId = _campus.CampusId,
            FirstName = "Leo",
            LastName = "Cruz",
            PupEmail = "leo@pup.edu.ph",
            Program = "BSCS",
            YearLevel = 3,
            Block = "1"
        };
        _db.Context.Attendees.Add(attendee);
        await _db.Context.SaveChangesAsync();
        await Booking.SyncSeatsAsync(_db.Context, _venue.VenueId, tier);

        var seat = await _db.Context.EventSeats.FirstAsync(s => s.EventId == ev.EventId);
        seat.AvailabilityStatus = SeatAvailability.Occupied;

        var order = new Order
        {
            StudentNumber = attendee.StudentNumber,
            EventId = ev.EventId,
            OrderReferenceCode = "TXK-2026-90001",
            OrderAmount = 0m,
            PaymentDueAt = DateTime.UtcNow,
            OrderStatus = OrderStatus.Confirmed
        };

        var orderItem = new OrderItem
        {
            Order = order,
            TicketTypeId = tier.TicketTypeId,
            Quantity = 1,
            UnitPrice = 0m
        };

        var ticket = new Ticket
        {
            TicketCode = "TXK-2026-90001",
            QrCodeToken = Guid.NewGuid().ToString("N"),
            TicketStatus = TicketStatus.Valid,
            IssuedAt = DateTime.UtcNow
        };

        _db.Context.Registrations.Add(new Registration
        {
            OrderItem = orderItem,
            EventId = ev.EventId,
            StudentNumber = attendee.StudentNumber,
            EventSeat = seat,
            RegistrationDate = DateTime.UtcNow,
            RegistrationStatus = RegistrationStatus.Confirmed,
            Ticket = ticket
        });
        await _db.Context.SaveChangesAsync();

        var result = await _controller.Index(null) as ViewResult;
        Assert.That(result, Is.Not.Null);

        var events = (result!.Model as IEnumerable<Event>)?.ToList();
        Assert.That(events, Is.Not.Null);
        Assert.That(events!.Count, Is.EqualTo(1));

        var target = events[0];
        var activeBookings = target.Registrations.Count(r => r.RegistrationStatus != RegistrationStatus.Cancelled);
        var remainingCapacity = target.Capacity - activeBookings;

        Assert.That(activeBookings, Is.EqualTo(1));
        Assert.That(remainingCapacity, Is.EqualTo(49));
    }
}