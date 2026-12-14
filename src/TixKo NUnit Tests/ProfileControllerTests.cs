// TC-O5

using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using TixKo.Controllers;
using TixKo.Models;

namespace TixKo.Tests;

[TestFixture]
public class ProfileControllerTests
{
    private SqliteTestDb _db = null!;
    private Mock<UserManager<ApplicationUser>> _userManagerMock = null!;
    private ProfileController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _db = new SqliteTestDb();
        _db.Context.Campuses.AddRange(
            new Campus { CampusId = 1, CampusName = "Sta. Mesa" },
            new Campus { CampusId = 2, CampusName = "Taguig" });

        _db.Context.Users.AddRange(
            new ApplicationUser { Id = "student-user-1", UserName = "maria@pup.edu.ph", Email = "maria@pup.edu.ph" },
            new ApplicationUser { Id = "org-user-1", UserName = "org@pup.edu.ph", Email = "org@pup.edu.ph" });

        _db.Context.Attendees.Add(new Attendee
        {
            StudentNumber = "2023-00001-TG-0",
            UserId = "student-user-1",
            CampusId = 1,
            FirstName = "Maria",
            LastName = "Santos",
            PupEmail = "maria@pup.edu.ph",
            Program = "BSIT",
            YearLevel = 1,
            Block = "1"
        });

        _db.Context.Organizers.Add(new Organizer
        {
            OrganizerId = 1,
            UserId = "org-user-1",
            OrganizerName = "Old Org",
            College = "Old College",
            CampusId = 1
        });

        _db.Context.SaveChanges();

        _userManagerMock = IdentityTestHelpers.CreateUserManagerMock();
        _controller = new ProfileController(_userManagerMock.Object, _db.Context)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>())
        };
    }

    [TearDown]
    public void TearDown()
    {
        _controller.Dispose();
        _db.Dispose();
        _db = null!;
        _userManagerMock = null!;
        _controller = null!;
    }

    private void SetCurrentUser(string userId)
    {
        _userManagerMock.Setup(u => u.GetUserId(It.IsAny<ClaimsPrincipal>())).Returns(userId);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.NameIdentifier, userId) },
                    "TestAuth"))
            }
        };
    }

    [Test]
    public async Task TC05_UpdatePreferences_ValidStudentFields_UpdatesAttendeeAndReturnsSuccess()
    {
        SetCurrentUser("student-user-1");

        var result = await _controller.UpdatePreferences(
            campusId: 2,
            firstName: "Maria Clara",
            middleName: "R.",
            lastName: "Santos",
            program: "BSCS",
            yearLevel: 3,
            block: "2",
            organizerName: null,
            college: null);

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ActionName, Is.EqualTo("Index"));
        Assert.That(_controller.TempData["Success"], Is.EqualTo("Transit profile updated."));

        var updated = await _db.Context.Attendees.SingleAsync(a => a.UserId == "student-user-1");
        Assert.That(updated.CampusId, Is.EqualTo(2));
        Assert.That(updated.FirstName, Is.EqualTo("Maria Clara"));
        Assert.That(updated.Program, Is.EqualTo("BSCS"));
        Assert.That(updated.YearLevel, Is.EqualTo(3));
        Assert.That(updated.Block, Is.EqualTo("2"));
    }

    [Test]
    public async Task TC05_UpdatePreferences_ValidOrganizerFields_UpdatesOrganizerAndReturnsSuccess()
    {
        SetCurrentUser("org-user-1");

        var result = await _controller.UpdatePreferences(
            campusId: 2,
            firstName: null,
            middleName: null,
            lastName: null,
            program: null,
            yearLevel: 0,
            block: null,
            organizerName: "PUP Robotics Club",
            college: "COE");

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(_controller.TempData["Success"], Is.EqualTo("Transit profile updated."));

        var updated = await _db.Context.Organizers.SingleAsync(o => o.UserId == "org-user-1");
        Assert.That(updated.CampusId, Is.EqualTo(2));
        Assert.That(updated.OrganizerName, Is.EqualTo("PUP Robotics Club"));
        Assert.That(updated.College, Is.EqualTo("COE"));
    }

    [Test]
    public async Task TC05_UpdatePreferences_MissingRequiredField_RejectsUpdateWithErrorMessage()
    {
        SetCurrentUser("student-user-1");

        var result = await _controller.UpdatePreferences(
            campusId: 2,
            firstName: "",
            middleName: null,
            lastName: "Santos",
            program: "BSCS",
            yearLevel: 3,
            block: "2",
            organizerName: null,
            college: null);

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(_controller.TempData["Error"], Is.EqualTo("Please fill in all required profile fields."));

        var unchanged = await _db.Context.Attendees.SingleAsync(a => a.UserId == "student-user-1");
        Assert.That(unchanged.FirstName, Is.EqualTo("Maria"));
        Assert.That(unchanged.CampusId, Is.EqualTo(1));
    }
}