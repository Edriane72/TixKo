//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using TixKo.Data;
//using TixKo.Models;
//using TixKo.ViewModels.Auth;

//namespace TixKo.Controllers;

//public class AccountController : Controller
//{
//    private readonly UserManager<ApplicationUser> _userManager;
//    private readonly SignInManager<ApplicationUser> _signInManager;
//    private readonly RoleManager<IdentityRole> _roleManager;

//    public AccountController(
//        UserManager<ApplicationUser> userManager,
//        SignInManager<ApplicationUser> signInManager,
//        RoleManager<IdentityRole> roleManager)
//    {
//        _userManager = userManager;
//        _signInManager = signInManager;
//        _roleManager = roleManager;
//    }

//    [HttpGet]
//    [AllowAnonymous]
//    public IActionResult Register(string? returnUrl = null)
//    {
//        if (User.Identity?.IsAuthenticated == true)
//        {
//            return RedirectToAction("Index", "Home");
//        }

//        ViewData["ReturnUrl"] = returnUrl;
//        return View(new RegisterViewModel());
//    }

//    [HttpPost]
//    [AllowAnonymous]
//    [ValidateAntiForgeryToken]
//    public async Task<IActionResult> Register(RegisterViewModel model, string? returnUrl = null)
//    {
//        ViewData["ReturnUrl"] = returnUrl;

//        if (!RoleSeeder.AllRoles.Contains(model.Role))
//        {
//            ModelState.AddModelError(nameof(model.Role), "Please select a valid role (Student or Organizer).");
//        }

//        if (model.Role == RoleSeeder.OrganizerRole && string.IsNullOrWhiteSpace(model.OrganizationName))
//        {
//            ModelState.AddModelError(nameof(model.OrganizationName), "Organization or department name is required for Organizer accounts.");
//        }

//        if (!ModelState.IsValid)
//        {
//            return View(model);
//        }

//        if (!await _roleManager.RoleExistsAsync(model.Role))
//        {
//            await _roleManager.CreateAsync(new IdentityRole(model.Role));
//        }

//        var normalizedEmail = model.Email.Trim().ToLowerInvariant();
//        var userRole = model.Role == RoleSeeder.OrganizerRole ? UserRole.Organizer : UserRole.Student;

//        var user = new ApplicationUser
//        {
//            UserName = normalizedEmail,
//            Email = normalizedEmail,
//            FullName = model.FullName.Trim(),
//            Role = userRole,
//            HomeCampusBranch = model.CampusBranch.Trim(),
//            AccessibleCampusLines = model.CampusBranch.Trim(),
//            StudentNumber = userRole == UserRole.Student ? model.StudentNumber?.Trim() : null,
//            CollegeOrProgram = userRole == UserRole.Organizer
//                ? model.OrganizationName?.Trim()
//                : model.CollegeOrDepartment?.Trim()
//        };

//        var createResult = await _userManager.CreateAsync(user, model.Password);
//        if (!createResult.Succeeded)
//        {
//            foreach (var error in createResult.Errors)
//            {
//                ModelState.AddModelError(string.Empty, error.Description);
//            }
//            return View(model);
//        }

//        var roleResult = await _userManager.AddToRoleAsync(user, model.Role);
//        if (!roleResult.Succeeded)
//        {
//            foreach (var error in roleResult.Errors)
//            {
//                ModelState.AddModelError(string.Empty, error.Description);
//            }
//            return View(model);
//        }

//        await _signInManager.SignInAsync(user, isPersistent: false);

//        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
//        {
//            return Redirect(returnUrl);
//        }

//        return RedirectByRole(model.Role);
//    }

//    [HttpGet]
//    [AllowAnonymous]
//    public IActionResult Login(string? returnUrl = null)
//    {
//        if (User.Identity?.IsAuthenticated == true)
//        {
//            return RedirectToAction("Index", "Home");
//        }

//        ViewData["ReturnUrl"] = returnUrl;
//        return View(new LoginViewModel());
//    }

//    [HttpPost]
//    [AllowAnonymous]
//    [ValidateAntiForgeryToken]
//    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
//    {
//        ViewData["ReturnUrl"] = returnUrl;

//        if (!ModelState.IsValid)
//        {
//            return View(model);
//        }

//        var user = await _userManager.FindByEmailAsync(model.Email.Trim());
//        if (user is null)
//        {
//            ModelState.AddModelError(string.Empty, "Invalid credentials. Please check your email and password.");
//            return View(model);
//        }

//        var signInResult = await _signInManager.PasswordSignInAsync(
//            user,
//            model.Password,
//            isPersistent: model.RememberMe,
//            lockoutOnFailure: false);

//        if (!signInResult.Succeeded)
//        {
//            ModelState.AddModelError(string.Empty, "Invalid credentials. Please check your email and password.");
//            return View(model);
//        }

//        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
//        {
//            return Redirect(returnUrl);
//        }

//        var roles = await _userManager.GetRolesAsync(user);
//        if (roles.Count == 0)
//        {
//            var expectedRole = user.Role.ToString();
//            if (!await _roleManager.RoleExistsAsync(expectedRole))
//            {
//                await _roleManager.CreateAsync(new IdentityRole(expectedRole));
//            }

//            await _userManager.AddToRoleAsync(user, expectedRole);
//            await _signInManager.RefreshSignInAsync(user);
//            roles = [expectedRole];
//        }

//        var primaryRole = roles.First();
//        return RedirectByRole(primaryRole);
//    }

//    [HttpPost]
//    [Authorize]
//    [ValidateAntiForgeryToken]
//    public async Task<IActionResult> Logout()
//    {
//        await _signInManager.SignOutAsync();
//        return RedirectToAction("Index", "Home");
//    }

//    [HttpGet]
//    [AllowAnonymous]
//    public IActionResult AccessDenied(string? returnUrl = null)
//    {
//        ViewData["ReturnUrl"] = returnUrl;
//        return View();
//    }

//    private IActionResult RedirectByRole(string role)
//    {
//        if (role == RoleSeeder.OrganizerRole)
//        {
//            return RedirectToAction("Dashboard", "Organizer");
//        }

//        return RedirectToAction("BrowseEvents", "Student");
//    }
//}
