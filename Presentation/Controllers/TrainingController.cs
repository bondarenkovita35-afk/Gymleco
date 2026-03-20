using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[Route("training-offers")]
public class TrainingController : Controller
{
    [Route("pt-training")]
    public IActionResult Pt()
    {
        return View();
    }

    [Route("group-training")]
    public IActionResult Group()
    {
        return View();
    }
}
