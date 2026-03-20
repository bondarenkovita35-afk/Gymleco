using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[Route("fitness-centers")]
public class FitnessCentersController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
