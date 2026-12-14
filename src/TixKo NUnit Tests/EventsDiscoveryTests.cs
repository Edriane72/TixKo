// TC-06 and TC-07

using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;
using TixKo.Controllers;
using TixKo.Models;

namespace TixKo.Tests;

[TestFixture]
public class EventsDiscoveryTests
{
    private SqliteTestDb _db = null!;
    private EventsController _controller = null!;

    [SetUp]
    public async Task SetUp()
    {
        _db = new SqliteTestDb();

        var staMesa = new Campus { CampusId = 1, CampusName = "Sta. Mesa" };
        var taguig = new Campus { CampusId = 2, CampusName = "Taguig" };
        var tech = new Category { CategoryId = 1, CategoryName = "Technology" };
        var sports = new Category { CategoryId = 2, CategoryName = "Sports" };

        _db.Context.Campuses.AddRange(staMesa, taguig);
        _db.Context.Categories.AddRange(tech, sports);
        await _db.Context.SaveChangesAsync();

        var venueMain = new Venue { VenueId = 1, VenueName = "Main Theater", CampusId = staMesa.CampusId };
        var venueTaguig = new Venue { VenueId = 2, VenueName = "Taguig Gym", CampusId = taguig.CampusId };
        var orgUser = new ApplicationUser { Id = "org-1", UserName = "org@pup.edu.ph", Email = "org@pup.edu.ph" };

        _db.Context.Venues.AddRange(venueMain, venueTaguig);
        _db.Context.Users.Add(orgUser);
        await _db.Context.SaveChangesAsync();

        var org = new Organizer
        {
            OrganizerId = 1,
            UserId = orgUser.Id,
            OrganizerName = "CCIS Guild",
            College = "CCIS",
            CampusId = staMesa.CampusId
        };
        _db.Context.Organizers.Add(org);
        await _db.Context.SaveChangesAsync();

        var targetDate = DateTime.Today.AddDays(5);
        var otherDate = DateTime.Today.AddDays(10);

        _db.Context.Events.AddRange(
            new Event
            {
                EventId = 1,
                OrganizerId = org.OrganizerId,
                VenueId = venueMain.VenueId,
                CategoryId = tech.CategoryId,
                EventName = "PUP Dev Summit",
                EventDescription = "Coding talks",
                EligibilityDescription = "Sta. Mesa students only",
                StartDateTime = targetDate.AddHours(9),
                EndDateTime = targetDate.AddHours(12),
                RegistrationDeadline = targetDate.AddDays(-1),
                EventStatus = EventStatus.Published,
                Capacity = 100
            },
            new Event
            {
                EventId = 2,
                OrganizerId = org.OrganizerId,
                VenueId = venueTaguig.VenueId,
                CategoryId = tech.CategoryId,
                EventName = "Taguig Hackathon",
                EventDescription = "Campus sprint",
                EligibilityDescription = "Taguig branch only",
                StartDateTime = targetDate.AddHours(9),
                EndDateTime = targetDate.AddHours(12),
                RegistrationDeadline = targetDate.AddDays(-1),
                EventStatus = EventStatus.Published,
                Capacity = 80
            },
            new Event
            {
                EventId = 3,
                OrganizerId = org.OrganizerId,
                VenueId = venueMain.VenueId,
                CategoryId = sports.CategoryId,
                EventName = "Draft Basketball Cup",
                EventDescription = "Not published yet",
                StartDateTime = targetDate.AddHours(9),
                EndDateTime = targetDate.AddHours(12),
                RegistrationDeadline = targetDate.AddDays(-1),
                EventStatus = EventStatus.Draft,
                Capacity = 50
            },
            new Event
            {
                EventId = 4,
                OrganizerId = org.OrganizerId,
                VenueId = venueMain.VenueId,
                CategoryId = tech.CategoryId,
                EventName = "Later Summit",
                EventDescription = "Different date",
                StartDateTime = otherDate.AddHours(9),
                EndDateTime = otherDate.AddHours(12),
                RegistrationDeadline = otherDate.AddDays(-1),
                EventStatus = EventStatus.Published,
                Capacity = 100
            });

        await _db.Context.SaveChangesAsync();
        _controller = new EventsController(_db.Context);
    }

    [TearDown]
    public void TearDown()
    {
        _controller.Dispose();
        _db.Dispose();
        _db = null!;
        _controller = null!;
    }

    [Test]
    public async Task TC06_Index_FiltersByBranchCategoryAndDate_ReturnsMatchingPublishedEventsOnly()
    {
        var targetDate = DateTime.Today.AddDays(5);

        var result = await _controller.Index(
            search: null,
            branch: "Sta. Mesa",
            category: "Technology",
            date: targetDate) as ViewResult;

        Assert.That(result, Is.Not.Null);
        var events = result!.Model as IEnumerable<Event>;
        Assert.That(events, Is.Not.Null);

        var list = events!.ToList();
        Assert.That(list.Count, Is.EqualTo(1));
        Assert.That(list[0].EventName, Is.EqualTo("PUP Dev Summit"));
    }

    [Test]
    public async Task TC07_EventDetails_ExposesEligibilityDescriptionForRestrictedEvent()
    {
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.NameIdentifier, "stu-1") },
                    "TestAuth"))
            }
        };

        var result = await _controller.Details(1) as ViewResult;

        Assert.That(result, Is.Not.Null);
        var ev = result!.Model as Event;
        Assert.That(ev, Is.Not.Null);
        Assert.That(ev!.EligibilityDescription, Is.EqualTo("Sta. Mesa students only"));
    }
}