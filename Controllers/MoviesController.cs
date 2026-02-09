using Microsoft.AspNetCore.Mvc;
using Mission6_Assignment.Models;

namespace Mission6_Assignment.Controllers;

public class MoviesController : Controller
{
    private MovieCollectionContext _context;
    public MoviesController(MovieCollectionContext temp)
    {
        _context = temp;
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Ratings = _context.Ratings.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Create(Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Add(movie);
            _context.SaveChanges();
            return RedirectToAction("Index", "Home");
        }
        else
        {
            ViewBag.Ratings = _context.Ratings.ToList();
            return View(movie);
        }
    }
}
