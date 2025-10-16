using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoryGameMVC.DAL;
using StoryGameMVC.Models;
using StoryGameMVC.Services;

namespace StoryGameMVC.Controllers;

public class BuildController(IStoryRepository repository, IUploadService uploadService) : Controller
{

    // Get-methode to list all stories - returns Index.cshtml
    public IActionResult Index()
    {
        var stories = repository.GetAllStoriesAsync();
        return View(stories);
    }

    // Get-methode to create a new story - returns EditStory.cshtml
    [HttpGet]
    public IActionResult CreateStory()
    {
        var story = new Story("New Story");
        return View("EditStory", story); // Uses the EditStory view for story creation
    }

    // POST: Save story as new or update existing
    [HttpPost]
    public IActionResult SaveStory(Story story)
    {
        if (ModelState.IsValid)
        {
            if (story.StoryId == 0)
            {
                repository.AddStoryAsync(story); // New story
            }
            else
            {
                repository.UpdateStoryAsync(story); // Existing story
            }
            return RedirectToAction("Index");
        }
        return View(story);
    }

    // GET: Fetch existing story for editing
    [HttpGet]
    public IActionResult EditStory(int id)
    {
        var story = repository.FindAsync(id);

        if (story == null)
            return NotFound();

        return View(story);
    }

    // POST: Delete story from db
    [HttpPost]
    public IActionResult DeleteStory(int id)
    {
        repository.DeleteStoryAsync(id);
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
            var fileUrl = await uploadService.UploadImageAsync(file);
            return Ok(new { filePath = fileUrl });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}