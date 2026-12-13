using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TixKo.Data;
using TixKo.Models;

namespace TixKo.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> StationGate(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (!string.IsNullOrWhiteSpace(returnUrl) && User.Identity?.IsAuthenticated != true)
            {
                ViewBag.ActiveTab = "register";
                if (TempData["Info"] == null && TempData["Error"] == null)
                {
                    TempData["Info"] = "You need to sign up or sign in first to access that page.";
                }
            }

            return await GateViewAsync();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string passcode, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(passcode))
            {
                return await GateErrorAsync("Email and passcode are required.");
            }

            var normalizedEmail = email.Trim();
            ViewBag.Email = normalizedEmail;

            var user = await _userManager.FindByEmailAsync(normalizedEmail);
            if (user == null)
            {
                return await GateErrorAsync("Invalid credentials.");
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName ?? normalizedEmail,
                passcode,
                isPersistent: false,
                lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                return await GateErrorAsync("Invalid credentials.");
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return await _userManager.IsInRoleAsync(user, "Organizer")
                ? RedirectToAction("Index", "ControlTower")
                : RedirectToAction("Index", "Events");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            string email,
            string passcode,
            string role,
            int campusId,
            string? firstName,
            string? middleName,
            string? lastName,
            string? studentNumber,
            string? program,
            int yearLevel,
            string? block,
            string? organizerName,
            string? college)
        {
            var isOrganizer = role == "Organizer";
            ViewBag.ActiveTab = "register";
            ViewBag.ActiveRole = isOrganizer ? "Organizer" : "Student";

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(passcode))
            {
                return await GateErrorAsync("Email and passcode are required.");
            }

            if (!await _context.Campuses.AnyAsync(c => c.CampusId == campusId))
            {
                return await GateErrorAsync("Select a campus.");
            }

            if (isOrganizer)
            {
                if (string.IsNullOrWhiteSpace(organizerName) || string.IsNullOrWhiteSpace(college))
                {
                    return await GateErrorAsync("Organization name and college are required for organizers.");
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
                    string.IsNullOrWhiteSpace(studentNumber) || string.IsNullOrWhiteSpace(program) ||
                    string.IsNullOrWhiteSpace(block) || yearLevel < 1)
                {
                    return await GateErrorAsync("Name, student number, program, year level and block are required for students.");
                }

                var number = studentNumber.Trim();
                if (number.Length > 20 || await _context.Attendees.AnyAsync(a => a.StudentNumber == number))
                {
                    return await GateErrorAsync("That student number is invalid or already registered.");
                }
            }

            var normalizedEmail = email.Trim().ToLowerInvariant();
            ViewBag.Email = normalizedEmail;

            if (await _userManager.FindByEmailAsync(normalizedEmail) != null)
            {
                return await GateErrorAsync("An account with that email is already registered.");
            }

            // The login and its profile row are saved together or not at all.
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var user = new ApplicationUser { UserName = normalizedEmail, Email = normalizedEmail };
            var createResult = await _userManager.CreateAsync(user, passcode);

            if (!createResult.Succeeded)
            {
                foreach (var error in createResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return await GateViewAsync();
            }

            await _userManager.AddToRoleAsync(user, isOrganizer ? "Organizer" : "Student");

            if (isOrganizer)
            {
                _context.Organizers.Add(new Organizer
                {
                    UserId = user.Id,
                    OrganizerName = organizerName!.Trim(),
                    College = college!.Trim(),
                    CampusId = campusId
                });
            }
            else
            {
                _context.Attendees.Add(new Attendee
                {
                    StudentNumber = studentNumber!.Trim(),
                    UserId = user.Id,
                    CampusId = campusId,
                    FirstName = firstName!.Trim(),
                    MiddleName = middleName?.Trim(),
                    LastName = lastName!.Trim(),
                    PupEmail = normalizedEmail,
                    Program = program!.Trim(),
                    YearLevel = yearLevel,
                    Block = block!.Trim()
                });
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            await _signInManager.SignInAsync(user, isPersistent: false);

            TempData["Success"] = $"Welcome aboard TixKo, {(isOrganizer ? organizerName : firstName)}!";

            return isOrganizer
                ? RedirectToAction("Index", "ControlTower")
                : RedirectToAction("Index", "Events");
        }

        [HttpGet]
        public IActionResult AccessDenied(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            TempData["Success"] = "You have exited the station gate.";
            return RedirectToAction("StationGate");
        }

        private async Task<IActionResult> GateViewAsync()
        {
            ViewBag.Campuses = await _context.Campuses.AsNoTracking().OrderBy(c => c.CampusId).ToListAsync();
            ViewBag.PublishedEvents = await _context.Events.AsNoTracking()
                .Include(e => e.Venue).ThenInclude(v => v!.Campus)
                .Where(e => e.EventStatus == EventStatus.Published && e.StartDateTime >= DateTime.Today)
                .OrderBy(e => e.StartDateTime)
                .ToListAsync();
            return View("StationGate");
        }

        private Task<IActionResult> GateErrorAsync(string message)
        {
            ModelState.AddModelError(string.Empty, message);
            return GateViewAsync();
        }
    }
}
