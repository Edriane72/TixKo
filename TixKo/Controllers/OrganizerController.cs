using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TixKo.Data;

namespace TixKo.Controllers;

/// <summary>
/// Role-protected Organizer checkpoint endpoints for QA verification.
/// Backend Developer (Sangilan) will integrate full Event CRUD and attendee management logic here.
/// </summary>
[Authorize(Roles = RoleSeeder.OrganizerRole)]
public class OrganizerController : Controller
{
    [HttpGet]
    public IActionResult Dashboard()
    {
        return View();
    }

    [HttpGet]
    public IActionResult CreateEvent()
    {
        return View();
    }
}
