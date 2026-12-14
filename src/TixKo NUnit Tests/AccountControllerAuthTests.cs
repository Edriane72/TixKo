// TC-01 to TC-04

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
public class AccountControllerAuthTests
{
    private SqliteTestDb _db = null!;
    private Mock<UserManager<ApplicationUser>> _userManagerMock = null!;
    private Mock<SignInManager<ApplicationUser>> _signInManagerMock = null!;
    private AccountController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _db = new SqliteTestDb();
        _db.Context.Campuses.Add(new Campus { CampusId = 1, CampusName = "Sta. Mesa" });
        _db.Context.SaveChanges();

        _userManagerMock = IdentityTestHelpers.CreateUserManagerMock();
        _signInManagerMock = IdentityTestHelpers.CreateSignInManagerMock(_userManagerMock.Object);

        _controller = new AccountController(
            _userManagerMock.Object,
            _signInManagerMock.Object,
            _db.Context)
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
        _signInManagerMock = null!;
        _controller = null!;
    }

    private void SetupCreateUserSuccess(string userId)
    {
        _userManagerMock.Setup(u => u.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
            .Callback<ApplicationUser, string>((u, _) =>
            {
                u.Id = userId;
                _db.Context.Users.Add(u);
                _db.Context.SaveChanges();
            })
            .ReturnsAsync(IdentityResult.Success);
    }

    [Test]
    public async Task TC01_Register_ValidStudent_CreatesUserAttendeeAndAssignsStudentRole()
    {
        _userManagerMock.Setup(u => u.FindByEmailAsync("juan@iskolarngbayan.pup.edu.ph"))
            .ReturnsAsync((ApplicationUser?)null);

        SetupCreateUserSuccess("user-student-1");

        _userManagerMock.Setup(u => u.AddToRoleAsync(It.IsAny<ApplicationUser>(), "Student"))
            .ReturnsAsync(IdentityResult.Success);

        _signInManagerMock.Setup(s => s.SignInAsync(It.IsAny<ApplicationUser>(), false, null))
            .Returns(Task.CompletedTask);

        var result = await _controller.Register(
            email: "juan@iskolarngbayan.pup.edu.ph",
            passcode: "Pass123!",
            role: "Student",
            campusId: 1,
            firstName: "Juan",
            middleName: "D.",
            lastName: "Dela Cruz",
            studentNumber: "2023-00001-MN-0",
            program: "BSCS",
            yearLevel: 2,
            block: "1",
            organizerName: null,
            college: null);

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ControllerName, Is.EqualTo("Events"));
        Assert.That(redirect.ActionName, Is.EqualTo("Index"));

        var attendee = await _db.Context.Attendees.SingleOrDefaultAsync(a => a.StudentNumber == "2023-00001-MN-0");
        Assert.That(attendee, Is.Not.Null);
        Assert.That(attendee!.UserId, Is.EqualTo("user-student-1"));
        Assert.That(attendee.FirstName, Is.EqualTo("Juan"));

        _userManagerMock.Verify(u => u.AddToRoleAsync(It.Is<ApplicationUser>(x => x.Id == "user-student-1"), "Student"), Times.Once);
    }

    [Test]
    public async Task TC01_Register_ValidOrganizer_CreatesUserOrganizerAndAssignsOrganizerRole()
    {
        _userManagerMock.Setup(u => u.FindByEmailAsync("org@pup.edu.ph"))
            .ReturnsAsync((ApplicationUser?)null);

        SetupCreateUserSuccess("user-org-1");

        _userManagerMock.Setup(u => u.AddToRoleAsync(It.IsAny<ApplicationUser>(), "Organizer"))
            .ReturnsAsync(IdentityResult.Success);

        _signInManagerMock.Setup(s => s.SignInAsync(It.IsAny<ApplicationUser>(), false, null))
            .Returns(Task.CompletedTask);

        var result = await _controller.Register(
            email: "org@pup.edu.ph",
            passcode: "Pass123!",
            role: "Organizer",
            campusId: 1,
            firstName: null,
            middleName: null,
            lastName: null,
            studentNumber: null,
            program: null,
            yearLevel: 0,
            block: null,
            organizerName: "PUP Tech Guild",
            college: "CCIS");

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ControllerName, Is.EqualTo("ControlTower"));
        Assert.That(redirect.ActionName, Is.EqualTo("Index"));

        var organizer = await _db.Context.Organizers.SingleOrDefaultAsync(o => o.UserId == "user-org-1");
        Assert.That(organizer, Is.Not.Null);
        Assert.That(organizer!.OrganizerName, Is.EqualTo("PUP Tech Guild"));
        Assert.That(organizer.College, Is.EqualTo("CCIS"));

        _userManagerMock.Verify(u => u.AddToRoleAsync(It.Is<ApplicationUser>(x => x.Id == "user-org-1"), "Organizer"), Times.Once);
    }

    [Test]
    public async Task TC02_Login_ValidStudentCredentials_RedirectsToEventsIndex()
    {
        var user = new ApplicationUser { Id = "u1", UserName = "student@pup.edu.ph", Email = "student@pup.edu.ph" };
        _userManagerMock.Setup(u => u.FindByEmailAsync("student@pup.edu.ph")).ReturnsAsync(user);
        _signInManagerMock.Setup(s => s.PasswordSignInAsync("student@pup.edu.ph", "Secret123!", false, false))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);
        _userManagerMock.Setup(u => u.IsInRoleAsync(user, "Organizer")).ReturnsAsync(false);

        var result = await _controller.Login("student@pup.edu.ph", "Secret123!");

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ControllerName, Is.EqualTo("Events"));
        Assert.That(redirect.ActionName, Is.EqualTo("Index"));
    }

    [Test]
    public async Task TC03_Login_InvalidCredentials_AddsInvalidCredentialsError()
    {
        var user = new ApplicationUser { Id = "u1", UserName = "student@pup.edu.ph", Email = "student@pup.edu.ph" };
        _userManagerMock.Setup(u => u.FindByEmailAsync("student@pup.edu.ph")).ReturnsAsync(user);
        _signInManagerMock.Setup(s => s.PasswordSignInAsync("student@pup.edu.ph", "WrongPass!", false, false))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Failed);

        await _controller.Login("student@pup.edu.ph", "WrongPass!");

        var errors = _controller.ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
        Assert.That(errors, Does.Contain("Invalid credentials."));
    }

    [Test]
    public async Task TC04_Login_OrganizerRole_RoutesToControlTower_WhileStudentRoutesToEvents()
    {
        var orgUser = new ApplicationUser { Id = "org-1", UserName = "org@pup.edu.ph", Email = "org@pup.edu.ph" };
        _userManagerMock.Setup(u => u.FindByEmailAsync("org@pup.edu.ph")).ReturnsAsync(orgUser);
        _signInManagerMock.Setup(s => s.PasswordSignInAsync("org@pup.edu.ph", "Secret123!", false, false))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);
        _userManagerMock.Setup(u => u.IsInRoleAsync(orgUser, "Organizer")).ReturnsAsync(true);

        var result = await _controller.Login("org@pup.edu.ph", "Secret123!");

        var redirect = result as RedirectToActionResult;
        Assert.That(redirect, Is.Not.Null);
        Assert.That(redirect!.ControllerName, Is.EqualTo("ControlTower"));
        Assert.That(redirect.ActionName, Is.EqualTo("Index"));
    }

    [Test]
    public async Task TC04_ControlTowerAction_WhenUserIsNotAnOrganizer_ReturnsForbid()
    {
        var controlTower = new ControlTowerController(_db.Context)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        new[] { new Claim(ClaimTypes.NameIdentifier, "non-organizer-user") },
                        "TestAuth"))
                }
            }
        };

        var result = await controlTower.Index(null);

        Assert.That(result, Is.InstanceOf<ForbidResult>());
    }
}