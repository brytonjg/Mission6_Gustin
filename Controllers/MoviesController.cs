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
        ViewBag.Categories = _context.Categories.ToList();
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
            ViewBag.Categories = _context.Categories.ToList();
            return View(movie);
        }
    }

    public IActionResult Index()
    {
        return View(_context.Movies.ToList());
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var movie = _context.Movies.Find(id);
        ViewBag.Categories = _context.Categories.ToList();
        return View(movie);
    }
    
    [HttpPost]
    public IActionResult Edit(Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Update(movie);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        else
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View(movie);
        }
    }
    
    [HttpPost]
    public IActionResult Delete(int id)
    {
        var movie = _context.Movies.Find(id);
        _context.Movies.Remove(movie);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}

