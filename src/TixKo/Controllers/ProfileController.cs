//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using TixKo.Models;

//namespace TixKo.Controllers
//{
//    [Authorize]
//    public class ProfileController : Controller
//    {
//        private readonly UserManager<ApplicationUser> _userManager;

//        public ProfileController(UserManager<ApplicationUser> userManager)
//        {
//            _userManager = userManager;
//        }

//        // GET: /Profile (Personal Transit Profile)
//        [HttpGet]
//        public async Task<IActionResult> Index()
//        {
//            var userId = _userManager.GetUserId(User);
//            if (string.IsNullOrEmpty(userId))
//            {
//                return Challenge();
//            }

//            var user = await _userManager.Users
//                .Include(u => u.TicketOrders)
//                    .ThenInclude(t => t.Event)
//                .FirstOrDefaultAsync(u => u.Id == userId);

//            if (user == null)
//            {
//                return NotFound();
//            }

//            return View(user);
//        }

//        // POST: /Profile/UpdatePreferences
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> UpdatePreferences(
//            string fullName,
//            string? studentNumber,
//            string? collegeOrProgram,
//            string? homeCampusBranch,
//            string[]? accessibleBranches)
//        {
//            var user = await _userManager.GetUserAsync(User);
//            if (user == null)
//            {
//                return NotFound();
//            }

//            if (!string.IsNullOrWhiteSpace(fullName))
//            {
//                user.FullName = fullName.Trim();
//            }

//            user.StudentNumber = studentNumber?.Trim();
//            user.CollegeOrProgram = collegeOrProgram?.Trim();
//            user.HomeCampusBranch = homeCampusBranch?.Trim();
//            user.AccessibleCampusLines = accessibleBranches != null && accessibleBranches.Length > 0
//                ? string.Join(",", accessibleBranches)
//                : null;

//            await _userManager.UpdateAsync(user);

//            TempData["Success"] = "Profile updated successfully.";
//            return RedirectToAction(nameof(Index));
//        }
//    }
//}
