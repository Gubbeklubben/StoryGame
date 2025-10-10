using Microsoft.AspNetCore.Mvc;
using StoryGameMVC.Models;

namespace StoryGameMVC.Controllers;

public class BuildController : Controller
{
    private readonly AppDbContext _context;

    public BuildController(AppDbContext context)
    {
        _context = context;
    }

    // Eksempel: liste alle historiar
    public IActionResult Index()
    {
        var stories = _context.Stories.ToList();
        return View(stories);
    }

    // GET-metode for å vise skjemaet for å legge til historie - returnerer AddStory.cshtml
    [HttpGet]
    public IActionResult AddStory()
    {
        var story = new Story("New Story");
        return View(story);
    }

    // POST-metode for å sende skjemaet til db
    [HttpPost]
    public IActionResult AddStory(Story story)
    {
        if (ModelState.IsValid)
        {
            _context.Stories.Add(story);
            _context.SaveChanges();
            return RedirectToAction("Index"); // Eller ein anna plass
        }
        return View(story);
    }
}