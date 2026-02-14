using Microsoft.AspNetCore.Mvc;
using Mission06_Jones.Models;

namespace Mission06_Jones.Controllers;

public class MovieController : Controller
{
    private readonly MovieContext _context;  // DB connection

    public MovieController(MovieContext context)
    {
        _context = context;
    }

    // GET: /Movie/AddMovie → shows empty form
    public IActionResult AddMovie()
    {
        return View();
    }

    // POST: Form submit → saves to DB
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMovie([Bind("Category,Title,Year,Director,Rating,Edited,LentTo,Notes")] Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Add(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Home");  // Back to home
        }
        return View(movie);  // Redisplay form with errors
    }
}