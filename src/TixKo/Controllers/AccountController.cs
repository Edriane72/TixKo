using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TixKo.Models;

namespace TixKo.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        [HttpGet]
        public IActionResult StationGate()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string passcode)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(passcode))
            {
                ModelState.AddModelError(string.Empty, "Email and passcode are required.");
                return View("StationGate");
            }

            var normalizedEmail = email.Trim();
            var user = await _userManager.FindByEmailAsync(normalizedEmail);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid credentials.");
                return View("StationGate");
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName ?? normalizedEmail,
                passcode,
                isPersistent: false,
                lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Invalid credentials.");
                return View("StationGate");
            }

            return user.Role == UserRole.Organizer
                ? RedirectToAction("Index", "ControlTower")
                : RedirectToAction("Index", "Events");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            string fullName,
            string email,
            string passcode,
            UserRole role,
            string? studentNumber,
            string? collegeOrProgram,
            string? homeCampusBranch)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(passcode))
            {
                ModelState.AddModelError(string.Empty, "Please complete all required fields.");
                return View("StationGate");
            }

            var normalizedEmail = email.Trim().ToLowerInvariant();
            var existing = await _userManager.FindByEmailAsync(normalizedEmail);
            if (existing != null)
            {
                ModelState.AddModelError(string.Empty, "An account with this email already exists.");
                return View("StationGate");
            }

            var user = new ApplicationUser
            {
                UserName = normalizedEmail,
                Email = normalizedEmail,
                FullName = fullName.Trim(),
                Role = role,
                StudentNumber = studentNumber?.Trim(),
                CollegeOrProgram = collegeOrProgram?.Trim(),
                HomeCampusBranch = homeCampusBranch?.Trim(),
                AccessibleCampusLines = homeCampusBranch?.Trim()
            };

            var createResult = await _userManager.CreateAsync(user, passcode);
            if (!createResult.Succeeded)
            {
                foreach (var error in createResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View("StationGate");
            }

            var roleName = role.ToString();
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole(roleName));
            }
            await _userManager.AddToRoleAsync(user, roleName);

            await _signInManager.SignInAsync(user, isPersistent: false);

            return user.Role == UserRole.Organizer
                ? RedirectToAction("Index", "ControlTower")
                : RedirectToAction("Index", "Events");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("StationGate");
        }
    }
}
