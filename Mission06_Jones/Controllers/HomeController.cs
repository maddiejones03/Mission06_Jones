using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission06_Jones.Models;

namespace Mission06_Jones.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
}