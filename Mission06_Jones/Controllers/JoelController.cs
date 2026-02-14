using Microsoft.AspNetCore.Mvc;

namespace Mission06_Jones.Controllers;

public class JoelController : Controller
{
    // GET
    public IActionResult GetToKnowJoel()
    {
        return View();
    }
}