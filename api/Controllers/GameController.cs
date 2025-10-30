using Microsoft.AspNetCore.Mvc;
using StoryGameMVC.Models;
using StoryGameMVC.Services;
using StoryGameMVC.DAL;

namespace StoryGameMVC.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class GameController(
    IStoryRepository storyRepository,
    IGameStateRepository gameStateRepository,
    IGameEngine gameEngine,
    ILogger<GameController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> StoryList()
    {
        var stories = await storyRepository.GetAllStoriesAsync();

        var storyDtos = stories.Select(story => new DTOs.StoryDto(
            StoryId: story.StoryId,
            Title: story.Title,
            Description: story.Description
        ));

        return Ok(storyDtos);
    }

    [HttpPost]
    public async Task<IActionResult> StartGame(int storyId)
    {
        if (storyId <= 0)
        {
            logger.LogWarning("Invalid storyId {storyId} provided to StartGame", storyId);
            return RedirectToHome();
        }

        var story = await storyRepository.FindStoryAsync(storyId);
        if (story == null)
        {
            logger.LogWarning("Story not found for storyId {storyId}", storyId);
            return NotFound();
        }

        var rootAct = await storyRepository.GetRootStoryActAsync(story);
        var gameState = await gameStateRepository.GetGameStateAsync();

        if (gameState == null)
        {
            logger.LogInformation("No existing game state found for user, creating new game state");
            await gameStateRepository.AddGameStateAsync(new GameState(rootAct));
        }
        else
        {
            logger.LogInformation("Existing game state found for user, starting new game with rootActId {rootActId}", rootAct.StoryActId);
            gameState.CurrentAct = rootAct;
            gameState.Environment.Clear();
            await gameStateRepository.UpdateGameStateAsync(gameState);
        }
        logger.LogInformation("Game started for storyId {storyId}", storyId);
        return RedirectToAction(nameof(GetCurrentStoryAct));
    }


    [HttpPost]
    public async Task<IActionResult> SubmitChoice([FromForm] string text)
    {
        var gameState = await gameStateRepository.GetGameStateWithStoryActAsync();

        if (gameState == null)
        {
            logger.LogWarning("Choice '{text}' submitted, but no active game state found", text);
            return RedirectToHome();
        }

        var storyActId = gameState.CurrentAct.StoryActId;
        var choice = gameState.CurrentAct.Choices
            .FirstOrDefault(choice => choice.Text == text);

        if (choice == null)
        {
            logger.LogWarning("Invalid choice '{text}' submitted for storyActId {storyActId}", text, storyActId);
            return BadRequest();
        }

        gameEngine.ExecuteChoice(choice, gameState);
        await gameStateRepository.UpdateGameStateAsync(gameState);

        logger.LogInformation("Choice '{text}' executed for storyActId {storyActId}", text, storyActId);

        // TODO: In memory storage for gameState between redirects?
        return RedirectToAction(nameof(GetCurrentStoryAct));
    }

    [HttpGet]
    public async Task<IActionResult> GetCurrentStoryAct()
    {
        var gameState = await gameStateRepository.GetGameStateWithStoryActAsync();

        if (gameState == null)
        {
            logger.LogWarning("Attempted to get current story act, but no active game state found");
            return RedirectToHome();
        }

        logger.LogInformation("Current StoryActId {storyActId} retrieved for game", gameState.CurrentAct.StoryActId);
        return null; //Ok("CurrentAct", gameState.CurrentAct);
    }

    private RedirectToActionResult RedirectToHome()
    {
        return RedirectToAction(nameof(Index), controllerName: "Home");
    }
}