using api.DAL;
using api.DTO.Request;
using api.DTO.Response;
using api.Exceptions;
using api.Models;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/game")]
public class GameController(
    IStoryRepository storyRepo,
    IGameStateRepository gameStateRepo,
    IGameEngine gameEngine,
    ILogger<GameController> logger) : ControllerBase
{
    private static GameStateDto CreateResponseDto(GameState gameState)
    {
        return new GameStateDto(
            gameState.CurrentAct.Title,
            gameState.CurrentAct.Description ?? "",
            gameState.CurrentAct.ImagePath,
            gameState.CurrentAct.Choices.Select(c => new ChoiceMinimalDto(c.Text))
        );
    }

    [Authorize]
    [HttpPost("start")]
    public async Task<IActionResult> StartGame([FromBody] int storyId)
    {
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
        {
            logger.LogWarning("Story not found for storyId {storyId}", storyId);
            return NotFound();
        }
        
        if (story.RootStoryActId == null)
            throw new RootActNotSetException(storyId);
        
        var rootAct = await storyRepo.FindStoryAct(
            story.RootStoryActId.Value, includeChoices: true);
        
        if (rootAct == null)
            throw new RootActNotFoundException(storyId);
        
        var gameState = await gameStateRepo.GetGameState();
        
        if (gameState == null)
        {
            logger.LogInformation("No existing game state found for user, creating new game state");
            gameState = new GameState(rootAct);
            await gameStateRepo.AddGameState(gameState);
        }
        else
        {
            logger.LogInformation("Existing game state found for user, starting new game with rootActId {rootActId}", rootAct.StoryActId);
            gameState.CurrentAct = rootAct;
            gameState.Environment.Clear();
            await gameStateRepo.UpdateGameState(gameState);
        }
        logger.LogInformation("Game started for storyId {storyId}", storyId);
        return Created("game", CreateResponseDto(gameState));
    }
    
    [Authorize]
    [HttpPost("execute-choice")]
    public async Task<IActionResult> ExecuteChoice([FromBody] ExecuteChoiceDto dto)
    {
        var gameState = await gameStateRepo.GetGameState(includeStoryAct: true);

        if (gameState == null)
        {
            logger.LogWarning("Choice '{text}' submitted, but no active game state found", dto.Text);
            return BadRequest();
        }

        var storyActId = gameState.CurrentAct.StoryActId;
        var choice = gameState.CurrentAct.Choices
            .FirstOrDefault(choice => choice.Text == dto.Text);

        if (choice == null)
        {
            logger.LogWarning("Invalid choice '{text}' submitted for storyActId {storyActId}", dto.Text, storyActId);
            return BadRequest();
        }
        
        gameEngine.ExecuteChoice(choice, gameState);
        await gameStateRepo.UpdateGameState(gameState);

        logger.LogInformation("Choice '{text}' executed for storyActId {storyActId}", dto.Text, storyActId);
        return Ok(CreateResponseDto(gameState));
    }

    [Authorize]
    [HttpGet("game-state")]
    public async Task<IActionResult> GetCurrentGameState()
    {
        var gameState = await gameStateRepo.GetGameState(includeStoryAct: true);

        if (gameState == null)
        {
            logger.LogWarning("Attempt to get game state, but no active game state found");
            return NotFound();
        }
        logger.LogInformation("Current StoryActId {storyActId} retrieved for game", gameState.CurrentAct.StoryActId);
        return Ok(CreateResponseDto(gameState));
    }
}