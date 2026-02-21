using Microsoft.AspNetCore.Mvc;
using Mission06_Jones.Models;

namespace Mission06_Jones.Controllers;

// Controller for handling all Movie-related actions
public class MovieController : Controller
{
    private readonly MovieContext _context; // Database context for accessing Movies and Categories tables

    // Constructor injects the MovieContext using dependency injection
    public MovieController(MovieContext temp)
    {
        _context = temp;
    }

    // GET: /Movie
    // Displays a Bootstrap-styled table of all movies in the database, ordered by title
    public IActionResult Index()
    {
        var allMovies = _context.Movies.OrderBy(x => x.Title).ToList(); // Retrieve all movies and sort by Title
        return View(allMovies); // Pass the list to the Index view
    }

    // GET: /Movie/AddMovie
    // Displays an empty form to add a new movie, with the categories loaded for the dropdown
    [HttpGet]
    public IActionResult AddMovie()
    {
        // Load all categories from the database and order them by name
        ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();

        // Pass an empty Movie object to the view so form fields are ready for user input
        return View(new Movie());
    }

    // POST: /Movie/AddMovie
    // Handles both creating a new movie and editing an existing one
    [HttpPost]
    public async Task<IActionResult> AddMovie(
        [Bind("MovieId,CategoryId,Title,Year,Director,Rating,Edited,LentTo,CopiedToPlex,Notes")] Movie movie)
    {
        if (ModelState.IsValid) // Check if all model validations pass
        {
            if (movie.MovieId == 0)
                _context.Add(movie);      // CREATE: If MovieId is 0, this is a new movie
            else
                _context.Update(movie);   // EDIT: Otherwise, update the existing movie

            await _context.SaveChangesAsync(); // Save changes to the database asynchronously
            return RedirectToAction("Index");  // Redirect to the list of movies
        }

        // If validation fails, reload categories for the dropdown and redisplay the form
        ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();
        return View(movie);
    }

    // GET: /Movie/Edit/{id}
    // Loads an existing movie and populates the form for editing
    [HttpGet]
    public IActionResult Edit(int id)
    {
        // Load categories for the dropdown
        ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();

        // Retrieve the movie to edit based on its ID
        var movieToEdit = _context.Movies.Single(x => x.MovieId == id);

        // Reuse the AddMovie view for editing
        return View("AddMovie", movieToEdit);
    }

    // POST: /Movie/Delete/{id}
    // Deletes a movie from the database after confirmation
    [HttpPost]
    public IActionResult Delete(int id)
    {
        // Find the movie by ID
        var movieToDelete = _context.Movies.Single(x => x.MovieId == id);

        // Remove the movie from the database
        _context.Movies.Remove(movieToDelete);
        _context.SaveChanges(); // Save the changes

        // Redirect back to the Index page to show the updated list
        return RedirectToAction("Index");
    }
}