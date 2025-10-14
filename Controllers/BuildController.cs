using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

    // Get-methode to list all stories - returns Index.cshtml
    public IActionResult Index()
    {
        var stories = _context.Stories.ToList();
        return View(stories);
    }

    // Get-methode to create a new story - returns EditStory.cshtml
    [HttpGet]
    public IActionResult CreateStory()
    {
        var story = new Story("New Story");
        return View("EditStory", story); // Uses the EditStory view for story creation
    }

    // Post: Save new story
    [HttpPost]
    public IActionResult CreateStory(Story story)
    {
        if (ModelState.IsValid)
        {
            _context.Stories.Add(story);
            _context.SaveChanges();
            return RedirectToAction("Index"); // Jump back to index after creating
        }
        return View("EditStory", story);
    }

    // GET: Fetch existing story for editing
    [HttpGet]
    public IActionResult EditStory(int id)
    {
        var story = _context.Stories
            .Include(s => s.StoryActs)
            .FirstOrDefault(s => s.StoryId == id);

        if (story == null)
            return NotFound();

        return View(story);
    }

    // POST: Save edited story to db
    [HttpPost]
    public IActionResult EditStory(Story story)
    {
        if (ModelState.IsValid)
        {
            _context.Stories.Update(story);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(story);
    }

    // POST: Delete story from db
    [HttpPost]
    public IActionResult DeleteStory(int id)
    {
        var story = _context.Stories.Find(id);
        if (story == null)
            return NotFound();

        _context.Stories.Remove(story);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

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