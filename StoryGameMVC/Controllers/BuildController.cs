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
        logger.LogInformation("Retrieved {storyCount} stories for build index", stories.Count());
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
        logger.LogInformation("Created new story with storyId {storyId}", story.StoryId);
        return RedirectToAction(nameof(EditStory), new { storyId = story.StoryId });
    }

    [HttpGet]
    public async Task<IActionResult> EditStory(int storyId)
    {
        var story = await repository.FindStoryAsyncIncludeActs(storyId);
        if (story == null)
        {
            logger.LogWarning("Attempted to edit non-existent story with storyId {storyId}", storyId);
            return BadRequest();
        }

        var viewModel = new EditStoryViewModel
        {
            StoryId = story.StoryId,
            Title = story.Title,
            Description = story.Description,
            StoryActs = story.StoryActs.Select(sa => (sa.StoryActId, sa.Title)),
            RootStoryActId = story.RootStoryActId
        };

        logger.LogInformation("Editing story with storyId {storyId}", storyId);
        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStory(EditStoryViewModel model)
    {
        var story = await repository.FindStoryAsyncIncludeActs(model.StoryId);
        if (story == null)
        {
            logger.LogWarning("Attempted to update non-existent story with storyId {storyId}", model.StoryId);
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            logger.LogWarning("Model state invalid when updating story with storyId {storyId}", model.StoryId);
            LogModelStateErrors();
            model.StoryActs = story.StoryActs.Select(sa => (sa.StoryActId, sa.Title));
            return View(nameof(EditStory), model);
        }

        story.Title = model.Title;
        story.Description = model.Description;

        await repository.UpdateStoryAsync(story);
        logger.LogInformation("Updated story with storyId {storyId}", story.StoryId);
        return RedirectToAction(nameof(EditStory), new { storyId = story.StoryId });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteStory(int storyId)
    {
        await repository.DeleteStoryAsync(storyId);
        logger.LogInformation("Deleted story with storyId {storyId}", storyId);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> AddStoryAct(int storyId)
    {
        var story = await repository.FindStoryAsync(storyId);
        if (story == null)
        {
            logger.LogWarning("Attempted to add story act to non-existent story with storyId {storyId}", storyId);
            return BadRequest();
        }

        var storyAct = new StoryAct
        {
            Title = "New Act",
            Description = string.Empty
        };

        // Use atomic repository method that adds the act and sets root if empty.
        var persistedAct = await repository.AddStoryActAndSetRootIfEmptyAsync(storyId, storyAct);

        logger.LogInformation("Added new story act with storyActId {storyActId} to storyId {storyId}",
            persistedAct.StoryActId, storyId);

        return RedirectToAction(nameof(EditStoryAct), new
        {
            storyId,
            storyActId = persistedAct.StoryActId
        });
    }

    [HttpPost]
    public async Task<IActionResult> SetRootAct(int storyId, int storyActId)
    {
        var story = await repository.FindStoryAsyncIncludeActs(storyId);
        if (story == null)
        {
            logger.LogWarning("Attempted to set root act for non-existent story with storyId {storyId}", storyId);
            return BadRequest();
        }

        var storyAct = await repository.FindStoryActAsync(storyActId);
        if (storyAct == null || storyAct.StoryId != storyId)
        {
            logger.LogWarning("Attempted to set root act to invalid storyActId {storyActId} for storyId {storyId}", storyActId, storyId);
            return BadRequest();
        }

        await repository.SetRootStoryActAsync(storyId, storyActId);
        logger.LogInformation("Set root act to storyActId {storyActId} for storyId {storyId}", storyActId, storyId);
        return RedirectToAction(nameof(EditStory), new { storyId });
    }

    [HttpGet]
    public async Task<IActionResult> EditStoryAct(int storyId, int storyActId)
    {
        var story = await repository.FindStoryAsyncIncludeActs(storyId);
        if (story == null)
        {
            logger.LogWarning("Attempted to edit story act for non-existent story with storyId {storyId}", storyId);
            return BadRequest();
        }

        var storyAct = await repository.FindStoryActAsync(storyActId);
        if (storyAct == null)
        {
            logger.LogWarning("Attempted to edit non-existent story act with storyActId {storyActId}", storyActId);
            return BadRequest();
        }

        if (storyAct.StoryId != story.StoryId)
        {
            logger.LogWarning("Attempted to edit story act with storyActId {storyActId} that does not belong to storyId {storyId}",
                storyActId, storyId);
            return BadRequest();
        }

        var viewModel = new EditStoryActViewModel
        {
            StoryId = story.StoryId,
            StoryActId = storyAct.StoryActId,
            Title = storyAct.Title,
            Description = storyAct.Description,
            Choices = [.. storyAct.Choices.Select(c => new ChoiceViewModel {
                Text = c.Text,
                Statements = [.. c.Statements.Select(ConvertStatementToViewModel)]
            })]
        };

        viewModel = HydrateEditStoryActViewModel(viewModel, story);
        logger.LogInformation("Editing story act with storyActId {storyActId} for storyId {storyId}", storyActId, storyId);
        return View(viewModel);
    }

    // Helper method to convert a Statement to a StatementViewModel
    private static StatementViewModel ConvertStatementToViewModel(Statement statement)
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
            },

            Statement.IfElse ifElse => new StatementViewModel
            {
                Type = "IfElse",
                ConditionVariable = ifElse.Condition switch
                {
                    Expression.Variable varExpr => varExpr.Name,
                    _ => throw new NotImplementedException("Only variables are supported for if/else conditions.")
                },
                IfBranch = [.. ifElse.IfBranch.Select(ConvertStatementToViewModel)],
                ElseBranch = [.. ifElse.ElseBranch.Select(ConvertStatementToViewModel)]
            },

            _ => throw new NotImplementedException($"Statement type {statement.GetType().Name} not implemented in model conversion."),
        };
    }

    private static EditStoryActViewModel HydrateEditStoryActViewModel(EditStoryActViewModel evm, Story story)
    {
        return evm with
        {
            StoryActs = story.StoryActs.Select(sa => (sa.StoryActId, sa.Title)),
            Choices = [.. evm.Choices
                .Select(cvm => cvm with
                {
                    Statements = [.. cvm.Statements.Select(svm => HydrateStatementViewModel(svm, story))]
                })
            ]
        };
    }

    private static StatementViewModel HydrateStatementViewModel(StatementViewModel svm, Story story)
    {
        return svm.Type switch
        {
            "AssignVariable" => svm,

            "IfElse" => svm with
            {
                IfBranch = [.. svm.IfBranch.Select(s => HydrateStatementViewModel(s, story))],
                ElseBranch = [.. svm.ElseBranch.Select(s => HydrateStatementViewModel(s, story))]
            },

            "GotoStoryAct" => svm with
            {
                StoryId = story.StoryId,
                StoryActs = story.StoryActs.Select(sa => (sa.StoryActId, sa.Title))
            },

            null => svm, // User has added a new statement but not selected type yet

            _ => throw new NotImplementedException($"Statement view model type {svm.Type} not implemented in hydration."),
        };
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStoryAct(EditStoryActViewModel model)
    {
        var story = await repository.FindStoryAsyncIncludeActs(model.StoryId);
        if (story == null)
        {
            logger.LogWarning("Attempted to update story act for non-existent story with storyId {storyId}", model.StoryId);
            return BadRequest();
        }

        var storyAct = await repository.FindStoryActAsync(model.StoryActId);
        if (storyAct == null)
        {
            logger.LogWarning("Attempted to update non-existent story act with storyActId {storyActId}", model.StoryActId);
            return BadRequest();
        }

        if (storyAct.StoryId != story.StoryId)
        {
            logger.LogWarning("Attempted to update story act with storyActId {storyActId} that does not belong to storyId {storyId}",
                model.StoryActId, model.StoryId);
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            logger.LogWarning("Model state invalid when updating story act with storyActId {storyActId}", model.StoryActId);
            LogModelStateErrors();
            model = HydrateEditStoryActViewModel(model, story);
            return View(nameof(EditStoryAct), model);
        }

        storyAct.Title = model.Title;
        storyAct.Description = model.Description;
        storyAct.Choices = [.. model.Choices.Select(cvm => new Choice {
            Text = cvm.Text,
            Statements = [.. cvm.Statements.Select(ConvertViewModelToStatement)]
        })];

        await repository.UpdateStoryActAsync(storyAct);
        logger.LogInformation("Updated story act with storyActId {storyActId} for storyId {storyId}", model.StoryActId, model.StoryId);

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
                svm.VariableName ?? throw new InvalidOperationException("VariableName cannot be null for AssignVariable statements."),
                svm.VariableValue
            ),

            "GotoStoryAct" => new Statement.GotoStoryAct(
                svm.TargetStoryActId
            ),

            "IfElse" => new Statement.IfElse(
                new Expression.Variable(svm.ConditionVariable
                    ?? throw new InvalidOperationException("ConditionVariable cannot be null for IfElse statements.")),
                [.. svm.IfBranch.Select(ConvertViewModelToStatement)],
                [.. svm.ElseBranch.Select(ConvertViewModelToStatement)]
            ),

            _ => throw new NotImplementedException($"Statement view model type {svm.Type} not implemented in model conversion."),
        };
    }

    [HttpPost]
    public async Task<IActionResult> DeleteStoryAct(int storyId, int storyActId)
    {
        await repository.DeleteStoryActAsync(storyActId);
        logger.LogInformation("Deleted story act with storyActId {storyActId} from storyId {storyId}", storyActId, storyId);
        return RedirectToAction(nameof(EditStory), new { storyId });
    }
    
    private void LogModelStateErrors()
    {
        foreach (var entry in ModelState)
        {
            foreach (var error in entry.Value.Errors)
            {
                logger.LogWarning("Validation failed for property {PropertyName}: {ErrorMessage}",
                    entry.Key, error.ErrorMessage);
            }
        }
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
            logger.LogInformation("Image uploaded successfully: {fileUrl}", fileUrl);
            return Ok(new { filePath = fileUrl });
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning("Image upload failed: {errorMessage}", ex.Message);
            return BadRequest();
        }
    }
}