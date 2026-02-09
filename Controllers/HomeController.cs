using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
// using Mission6_Gustin.Models;

namespace Mission6_Assignment.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult AboutJoel()
    {
        return View();
    }


}