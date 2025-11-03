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
            gameState.CurrentAct.ImagePath,
            gameState.CurrentAct.Choices.Select(c => new ChoiceResponseDto(c.ChoiceId, c.Text, c.Statements))
        );
    }

    [HttpPost("start/{storyId:int}")]
    public async Task<IActionResult> StartGame(int storyId)
    {
        if (storyId <= 0)
        {
            logger.LogWarning("Invalid storyId {storyId} provided to StartGame", storyId);
            return BadRequest();
        }

        var story = await storyRepository.FindStory(storyId);
        if (story == null)
        {
            logger.LogWarning("Story not found for storyId {storyId}", storyId);
            return NotFound();
        }

        var rootAct = await storyRepository.GetRootStoryAct(story);
        var gameState = await gameStateRepository.GetGameState();

        if (gameState == null)
        {
            logger.LogInformation("No existing game state found for user, creating new game state");
            gameState = new GameState(rootAct);
            await gameStateRepository.AddGameState(gameState);
        }
        else
        {
            logger.LogInformation("Existing game state found for user, starting new game with rootActId {rootActId}", rootAct.StoryActId);
            gameState.CurrentAct = rootAct;
            gameState.Environment.Clear();
            await gameStateRepository.UpdateGameState(gameState);
        }
        logger.LogInformation("Game started for storyId {storyId}", storyId);
        return Created("game-state", CreateResponseDto(gameState));
    }
    

    [HttpPost("execute-choice")]
    public async Task<IActionResult> ExecuteChoice([FromBody] ChoiceRequestDto choiceDto)
    {
        var gameState = await gameStateRepository.GetGameState(includeStoryAct: true);

        if (gameState == null)
        {
            logger.LogWarning("Choice '{text}' submitted, but no active game state found", choiceDto.Text);
            return BadRequest();
        }

        var storyActId = gameState.CurrentAct.StoryActId;
        var choice = gameState.CurrentAct.Choices
            .FirstOrDefault(choice => choice.Text == choiceDto.Text); // Use DTO text

        if (choice == null)
        {
            logger.LogWarning("Invalid choice '{text}' submitted for storyActId {storyActId}", choiceDto.Text, storyActId);
            return BadRequest();
        }
        
        gameEngine.ExecuteChoice(choice, gameState);
        await gameStateRepository.UpdateGameState(gameState);

        logger.LogInformation("Choice '{text}' executed for storyActId {storyActId}", choiceDto.Text, storyActId);
        return Ok(CreateResponseDto(gameState));
    }

    [HttpGet("game-state")]
    public async Task<IActionResult> GetCurrentGameState()
    {
        var gameState = await gameStateRepository.GetGameState(includeStoryAct: true);

        if (gameState == null)
        {
            logger.LogWarning("Attempt to get game state, but no active game state found");
            return NotFound();
        }
        logger.LogInformation("Current StoryActId {storyActId} retrieved for game", gameState.CurrentAct.StoryActId);
        return Ok(CreateResponseDto(gameState));
    }
}