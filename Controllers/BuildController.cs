using Microsoft.AspNetCore.Mvc;
using StoryGameMVC.Models;
using StoryGameMVC.Services;

namespace StoryGameMVC.Controllers;

public class BuildController : Controller
{
    private readonly StoryDbContext _context;
    private readonly IUploadService _uploadService;

    public BuildController(StoryDbContext context, IUploadService uploadService)
    {
        _context = context;
        _uploadService = uploadService;
    }

    // Eksempel: liste alle historiar
    public IActionResult Index()
    {
        var stories = _context.Stories.ToList();
        return View(stories);
    }

    // GET-metode for å vise skjemaet for å redigere historie - returnerer EditStory.cshtml
    [HttpGet]
    public IActionResult EditStory()
    {
        var story = new Story("New Story");
        return View(story);
    }

    // POST-metode for å sende skjemaet til db
    [HttpPost]
    public IActionResult EditStory(Story story)
    {
        if (ModelState.IsValid)
        {
            _context.Stories.Add(story);
            _context.SaveChanges();
            return RedirectToAction("Index"); // Eller ein anna plass
        }
        return View(story);
    }
    // Legg til fleire handlingar for å opprette, redigere og slette historier, story acts og lenker


    // Upload image action
    // TODO: Add parameter(s) to associate image with a given story act,
    // and save the returned file path in the correct row in the DB
    [HttpPost]
    public async Task<IActionResult> UploadImage(IFormFile file)
    {
        try
        {
            var fileUrl = await _uploadService.UploadImageAsync(file);
            return Ok(new { filePath = fileUrl });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}