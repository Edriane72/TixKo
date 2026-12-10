using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TixKo.Data;

namespace TixKo.Controllers;

/// <summary>
/// Role-protected Student checkpoint endpoints for QA verification.
/// Backend Developer (Sangilan) will integrate full event browsing and ticket booking logic here.
/// </summary>
[Authorize(Roles = RoleSeeder.StudentRole)]
public class StudentController : Controller
{
    [HttpGet]
    public IActionResult BrowseEvents()
    {
        return View();
    }

    [HttpGet]
    public IActionResult MyTickets()
    {
        return View();
    }
}
