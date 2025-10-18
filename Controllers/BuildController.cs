using Microsoft.AspNetCore.Mvc;
using StoryGameMVC.DAL;
using StoryGameMVC.Models;
using StoryGameMVC.Services;
using StoryGameMVC.ViewModels;
using StoryGameMVC.ViewModels.Statement;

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

    [HttpPost]
    public async Task<IActionResult> CreateStory()
    {
        var story = new Story()
        {
            Title = "New Story",
            Description = string.Empty
        };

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
            story.Title,
            story.Description,
            story.StoryActs.Select(sa => (sa.StoryActId, sa.Title))
        );
        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStory(int storyId, string title, string description)
    {
        var story = await repository.FindStoryAsync(storyId);
        if (story == null)
            return BadRequest();

        story.Title = title;
        story.Description = description;

        await repository.UpdateStoryAsync(story);
        return RedirectToAction(nameof(EditStory), new { storyId = story.StoryId });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteStory(int id)
    {
        // TODO: Ask confirmation I guess
        // Could use a Bootstrap modal in the frontend to confirm deletion
        await repository.DeleteStoryAsync(id);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> AddStoryAct(int storyId)
    {
        var story = await repository.FindStoryAsync(storyId);

        if (story == null)
            return BadRequest();

        var storyAct = new StoryAct
        {
            Title = "New Act"
        };
        story.StoryActs.Add(storyAct);
        await repository.UpdateStoryAsync(story);

        return RedirectToAction(nameof(EditStoryAct), new
        {
            storyId = story.StoryId,
            storyActId = storyAct.StoryActId
        });
    }

    [HttpGet]
    public async Task<IActionResult> EditStoryAct(int storyId, int storyActId)
    {
        var story = await repository.FindStoryAsyncIncludeActs(storyId);

        if (story == null)
            return BadRequest();

        var storyAct = await repository.FindStoryActAsync(storyActId);

        if (storyAct == null)
            return BadRequest();

        var viewModel = new EditStoryActViewModel(
            story.StoryId,
            storyAct.StoryActId,
            storyAct.Title,
            storyAct.Description,
            story.StoryActs.Select(sa => (sa.StoryActId, sa.Title)),
            [.. storyAct.Choices.Select(c => new ChoiceViewModel(
                c.Text,
                [.. c.Statements.Select(s => ConvertStatementToViewModel(s, story))]
            ))]
        );
        return View(viewModel);
    }

    // Helper method to build the appropriate StatementViewModelBase implementation from a Statement
    private static StatementViewModelBase ConvertStatementToViewModel(Statement statement, Story story)
    {
        return statement switch
        {
            Statement.AssignVariable assignVar => new AssignVariableViewModel(
                assignVar.Name,
                assignVar.Value switch
                {
                    Expression.Literal literal => literal.Value.ToString(),
                    _ => throw new NotImplementedException("Only literals are supported for the right-hand side of assignments.")
                }
            ),

            Statement.GotoStoryAct gotoAct => new GotoStoryActViewModel(
                gotoAct.StoryActId,
                story.StoryActs.Select(sa => (sa.StoryActId, sa.Title))
            ),

            Statement.IfElse ifElse => new IfElseViewModel
            (
                ifElse.Condition switch
                {
                    Expression.Variable varExpr => varExpr.Name,
                    _ => throw new NotImplementedException("Only variables are supported for if/else conditions.")
                },
                [.. ifElse.IfBranch.Select(s => ConvertStatementToViewModel(s, story))],
                [.. ifElse.ElseBranch.Select(s => ConvertStatementToViewModel(s, story))]
            ),

            _ => throw new NotImplementedException($"Statement type {statement.GetType().Name} not implemented in view model."),
        };
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStoryAct(int storyActId, string title, string description)
    {
        var storyAct = await repository.FindStoryActWithStoryAsync(storyActId);
        if (storyAct == null)
            return BadRequest();

        storyAct.Title = title;
        storyAct.Description = description;

        await repository.UpdateStoryActAsync(storyAct);
        return RedirectToAction(nameof(EditStoryAct), new
        {
            storyId = storyAct.StoryId,
            storyActId = storyAct.StoryActId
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
}