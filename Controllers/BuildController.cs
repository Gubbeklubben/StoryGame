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

    // Legg til fleire handlingar for å opprette, redigere og slette historier, story acts og lenker
}