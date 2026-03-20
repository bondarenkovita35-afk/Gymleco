using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[Route("memberships")]
public class MembershipsController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
