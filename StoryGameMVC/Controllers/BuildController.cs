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

        var viewModel = new EditStoryViewModel
        {
            StoryId = story.StoryId,
            Title = story.Title,
            Description = story.Description,
            StoryActs = story.StoryActs.Select(sa => (sa.StoryActId, sa.Title))
        };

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
            Title = "New Act",
            Description = string.Empty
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

        if (storyAct.StoryId != story.StoryId)
            return BadRequest(); // Story act does not belong to the specified story

        var viewModel = new EditStoryActViewModel
        {
            StoryId = story.StoryId,
            StoryActId = storyAct.StoryActId,
            Title = storyAct.Title,
            Description = storyAct.Description,
            StoryActs = story.StoryActs.Select(sa => (sa.StoryActId, sa.Title)),
            Choices = [.. storyAct.Choices.Select(c => new ChoiceViewModel {
                ChoiceId = c.ChoiceId,
                Text = c.Text,
                Statements = [.. c.Statements.Select(s => ConvertStatementToViewModel(s, story))]
            })]
        };
        return View(viewModel);
    }

    // Helper method to convert a Statement to a StatementViewModel
    private static StatementViewModel ConvertStatementToViewModel(Statement statement, Story story)
    {
        return statement switch
        {
            Statement.AssignVariable assignVariable => new StatementViewModel
            {
                Type = "AssignVariable",
                VariableName = assignVariable.Name,
                VariableValue = assignVariable.Value switch
                {
                    Expression.Literal literal => literal.Value,
                    _ => throw new NotImplementedException("Only literals are supported for the right-hand side of assignments.")
                }
            },

            Statement.GotoStoryAct gotoAct => new StatementViewModel
            {
                Type = "GotoStoryAct",
                TargetStoryActId = gotoAct.StoryActId,
                StoryId = story.StoryId,
                StoryActs = story.StoryActs.Select(sa => (sa.StoryActId, sa.Title))
            },

            Statement.IfElse ifElse => new StatementViewModel
            {
                Type = "IfElse",
                ConditionVariable = ifElse.Condition switch
                {
                    Expression.Variable varExpr => varExpr.Name,
                    _ => throw new NotImplementedException("Only variables are supported for if/else conditions.")
                },
                IfBranch = [.. ifElse.IfBranch.Select(s => ConvertStatementToViewModel(s, story))],
                ElseBranch = [.. ifElse.ElseBranch.Select(s => ConvertStatementToViewModel(s, story))]
            },

            _ => throw new NotImplementedException($"Statement type {statement.GetType().Name} not implemented in model conversion."),
        };
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStoryAct(EditStoryActViewModel model)
    {
        var story = await repository.FindStoryAsyncIncludeActs(model.StoryId);
        if (story == null)
            return BadRequest();

        var storyAct = await repository.FindStoryActAsync(model.StoryActId);
        if (storyAct == null)
            return BadRequest();

        if (storyAct.StoryId != story.StoryId)
            return BadRequest(); // Story act does not belong to the specified story

        storyAct.Title = model.Title;
        storyAct.Description = model.Description;
        storyAct.Choices = [.. model.Choices.Select(cvm => new Choice {
            Text = cvm.Text,
            Statements = [.. cvm.Statements.Select(ConvertViewModelToStatement)]
        })];

        await repository.UpdateStoryActAsync(storyAct);
        return RedirectToAction(nameof(EditStoryAct), new
        {
            storyId = storyAct.StoryId,
            storyActId = storyAct.StoryActId
        });
    }

    // Helper method to build the correct Statement type from a given StatementViewModel
    private static Statement ConvertViewModelToStatement(StatementViewModel svm)
    {
        return svm.Type switch
        {
            "AssignVariable" => new Statement.AssignVariable(
                svm.VariableName,
                svm.VariableValue
            ),

            "GotoStoryAct" => new Statement.GotoStoryAct(
                svm.TargetStoryActId
            ),

            "IfElse" => new Statement.IfElse(
                new Expression.Variable(svm.ConditionVariable),
                [.. svm.IfBranch.Select(ConvertViewModelToStatement)],
                [.. svm.ElseBranch.Select(ConvertViewModelToStatement)]
            ),

            _ => throw new NotImplementedException($"Statement view model type {svm.Type} not implemented in model conversion."),
        };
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