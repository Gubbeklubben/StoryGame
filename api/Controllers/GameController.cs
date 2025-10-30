using api.DAL;
using api.DTO;
using api.Models;
using api.Services;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/game")]
public class GameController(
    IStoryRepository storyRepository,
    IGameStateRepository gameStateRepository,
    IGameEngine gameEngine,
    ILogger<GameController> logger) : ControllerBase
{
    private static GameStateDto CreateResponseDto(GameState gameState)
    {
        return new GameStateDto(
            gameState.CurrentAct.Title,
            gameState.CurrentAct.Description ?? "",
            gameState.CurrentAct.Choices.Select(c => c.Text));
    }
    
    [HttpGet("stories")]
    public async Task<IActionResult> StoryList()
    {
        var stories = await storyRepository.GetAllStoriesAsync();
        var dto = stories.Select(s =>
            new StoryListItemDto(
                s.StoryId,
                s.Title,
                s.Description));
        
        return Ok(dto);
    }

    [HttpPost("start/{storyId:int}")]
    public async Task<IActionResult> StartGame(int storyId)
    {
        if (storyId <= 0)
        {
            logger.LogWarning("Invalid storyId {storyId} provided to StartGame", storyId);
            return BadRequest();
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
            gameState = new GameState(rootAct);
            await gameStateRepository.AddGameStateAsync(gameState);
        }
        else
        {
            logger.LogInformation("Existing game state found for user, starting new game with rootActId {rootActId}", rootAct.StoryActId);
            gameState.CurrentAct = rootAct;
            gameState.Environment.Clear();
            await gameStateRepository.UpdateGameStateAsync(gameState);
        }
        logger.LogInformation("Game started for storyId {storyId}", storyId);
        return Created("game-state", CreateResponseDto(gameState));
    }
    

    [HttpPost("execute-choice")]
    public async Task<IActionResult> ExecuteChoice([FromBody] string text)
    {
        var gameState = await gameStateRepository.GetGameStateWithStoryActAsync();

        if (gameState == null)
        {
            logger.LogWarning("Choice '{text}' submitted, but no active game state found", text);
            return BadRequest();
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
        return Ok(CreateResponseDto(gameState));
    }

    [HttpGet("game-state")]
    public async Task<IActionResult> GetCurrentGameState()
    {
        var gameState = await gameStateRepository.GetGameStateWithStoryActAsync();

        if (gameState == null)
        {
            logger.LogWarning("Attempt to get game state, but no active game state found");
            return NotFound();
        }
        logger.LogInformation("Current StoryActId {storyActId} retrieved for game", gameState.CurrentAct.StoryActId);
        return Ok(CreateResponseDto(gameState));
    }
}