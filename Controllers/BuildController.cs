using Microsoft.AspNetCore.Mvc;
using StoryGameMVC.DAL;
using StoryGameMVC.Models;
using StoryGameMVC.Services;
using StoryGameMVC.ViewModels;

namespace StoryGameMVC.Controllers;

public class BuildController(
    IStoryRepository repository,
    IUploadService uploadService,
    ILogger<BuildController> logger) : Controller
{
    public async Task<IActionResult> Index()
    {
        // TODO: Filter out unpublished
        var stories = await repository.GetAllStoriesAsync();
        return View(stories);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateStory()
    {
        var story = new Story();
        await repository.AddStoryAsync(story);
        return RedirectToAction(nameof(EditStory), new { storyId = story.StoryId });
    }
    
    [HttpGet]
    public async Task<IActionResult> EditStory(int storyId)
    {
        var story = await repository.FindStoryAsyncIncludeActs(storyId);

        if (story == null)
            return BadRequest();

        var viewModel = new EditStoryViewModel(
            story.StoryId,
            story.Title ?? string.Empty,
            story.Description ?? string.Empty,
            story.StoryActs.Select(act => (act.StoryActId, act.Title)).ToList());
        
        return View(viewModel);
    }
    
    [HttpPost]
    public async Task<IActionResult> UpdateStory(Story story)
    {
        await repository.UpdateStoryAsync(story);   
        return RedirectToAction(nameof(EditStory), new { storyId = story.StoryId });
    }
    
    [HttpPost]
    public async Task<IActionResult> DeleteStory(int id)
    {
        // TODO: Ask confirmation I guess
        await repository.DeleteStoryAsync(id);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> EditStoryAct(int storyId, int storyActId)
    {
        var story = await repository.FindStoryAsyncIncludeActs(storyId);
        
        if (story == null)
            return BadRequest();
        
        var activeAct = story.StoryActs
            .FirstOrDefault(act => act.StoryActId == storyActId);
        
        if (activeAct == null)
            return BadRequest();

        var viewModel = new EditStoryViewModel(
            story.StoryId,
            story.Title ?? string.Empty,
            story.Description ?? string.Empty,
            story.StoryActs.Select(act => (act.StoryActId, act.Title)).ToList(),
            activeAct);
        
        return View(nameof(EditStory), viewModel);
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