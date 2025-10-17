using Microsoft.AspNetCore.Mvc;
using StoryGameMVC.DAL;
using StoryGameMVC.Models;
using StoryGameMVC.Models.DTO;
using StoryGameMVC.Services;
using StoryGameMVC.ViewModels;

namespace StoryGameMVC.Controllers;

public class BuildController(
    IStoryRepository repository,
    IUploadService uploadService,
    ILogger<BuildController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // TODO: Filter out unpublished
        var stories = await repository.GetAllStoriesAsync();
        return View(stories);
    }
    
    [HttpGet]
    public async Task<IActionResult> EditStory(
        int storyId,
        StoryActState storyActState = StoryActState.NoneSelected,
        int? selectedStoryActId = null)
    {
        var story = await repository.FindStoryAsyncIncludeActs(storyId);

        if (story == null)
            return BadRequest();

        StoryAct? selectedStoryAct = null;
        
        if (storyActState == StoryActState.Update)
        {
            if  (selectedStoryActId == null)
                return BadRequest();
            
            selectedStoryAct = story.StoryActs.FirstOrDefault(act =>
                act.StoryActId == selectedStoryActId);
            
        }
        var viewModel = CreatViewModel(story, storyActState, selectedStoryAct);
        return View(viewModel);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateStory()
    {
        var story = new Story();
        await repository.AddStoryAsync(story);
        return RedirectToAction(nameof(EditStory), new { storyId = story.StoryId });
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

    [HttpPost]
    public async Task<IActionResult> AddStoryAct(AddStoryActDto dto)
    {
        var story = await repository.FindStoryAsync(dto.StoryId);
        
        if (story == null)
            return BadRequest();
        
        var storyAct = new StoryAct(dto.Title, dto.Description);
        story.StoryActs.Add(storyAct);
        await repository.UpdateStoryAsync(story);
        
        return RedirectToAction(nameof(EditStory), new
        {
            storyId = story.StoryId,
            storyActState = StoryActState.Update,
            selectedStoryActId = storyAct.StoryActId
        });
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

    private static EditStoryViewModel CreatViewModel(
        Story story,
        StoryActState storyActState = StoryActState.NoneSelected,
        StoryAct? selectedStoryAct = null)
    {
        return new EditStoryViewModel(
            story.StoryId,
            story.Title ?? string.Empty,
            story.Description ?? string.Empty,
            story.StoryActs.Select(act => (act.StoryActId, act.Title)).ToList(),
            storyActState,
            selectedStoryAct);
    }
}