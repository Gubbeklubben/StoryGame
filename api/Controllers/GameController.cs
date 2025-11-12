using api.DAL;
using api.DTO.Request;
using api.DTO.Response;
using api.Exceptions;
using api.Models;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/game")]
public class GameController(
    IStoryRepository storyRepo,
    IGameStateRepository gameStateRepo,
    UserManager<AuthUser> userManager,
    IGameEngine gameEngine,
    ILogger<GameController> logger) : ControllerBase
{
    [Authorize]
    [HttpPost("start")]
    public async Task<ActionResult<GameStateDto>> StartGame([FromBody] int storyId)
    {
        var user = await userManager.GetUserAsync(HttpContext.User);
        if (user == null)
            return Unauthorized();
        
        var story = await storyRepo.FindStory(storyId);
        if (story == null)
            return StoryNotFound(storyId);
        
        if (story.RootStoryActId == null)
            throw new RootActNotSetException(storyId);
        
        var rootAct = await storyRepo.FindStoryAct(
            story.RootStoryActId.Value, includeChoices: true);
        
        if (rootAct == null)
            throw new RootActNotFoundException(storyId);
        
        var gameState = await gameStateRepo.FindByAuthUserId(user.Id);
        return gameState != null
            ? await ResetGameState(gameState, rootAct, user)
            : await CreateGameState(rootAct, user);
    }
    
    [Authorize]
    [HttpPost("execute-choice")]
    public async Task<ActionResult<GameStateDto>> ExecuteChoice([FromBody] ExecuteChoiceDto dto)
    {
        var user = await userManager.GetUserAsync(HttpContext.User);
        if (user == null)
            return Unauthorized();
        
        var gameState = await gameStateRepo.FindByAuthUserId(user.Id, includeStoryAct: true);
        if (gameState == null)
            return HasNoGameState(user);
        
        var choice = gameState.CurrentAct.Choices
            .FirstOrDefault(choice => choice.Text == dto.Text);

        if (choice == null)
            return InvalidChoice(user, gameState.CurrentAct.StoryActId);
                
        gameEngine.ExecuteChoice(choice, gameState);
        await gameStateRepo.UpdateGameState(gameState);
        
        return Ok(CreateResponseDto(gameState));
    }

    [Authorize]
    [HttpGet("game-state")]
    public async Task<ActionResult<GameStateDto>> GetGameState()
    {
        var user = await userManager.GetUserAsync(HttpContext.User);
        if (user == null)
            return Unauthorized();
        
        var gameState = await gameStateRepo.FindByAuthUserId(user.Id, includeStoryAct: true);
        if (gameState == null)
        {
            logger.LogWarning("Could not find game state for user {user}", user.UserName);
            return NotFound();
        }
        
        return Ok(CreateResponseDto(gameState));
    }

    private async Task<ActionResult<GameStateDto>> CreateGameState(
        StoryAct rootAct,
        AuthUser user)
    {
        var gameState = new GameState(rootAct, user.Id);
        await gameStateRepo.AddGameState(gameState);
        logger.LogInformation("Created game state for user {user}", user.UserName);
        return Ok(CreateResponseDto(gameState));
    }

    private async Task<ActionResult<GameStateDto>> ResetGameState(
        GameState gameState,
        StoryAct rootAct,
        AuthUser user)
    {
        gameState.CurrentAct = rootAct;
        gameState.Environment.Clear();
        await gameStateRepo.UpdateGameState(gameState);
        logger.LogInformation("Reset game state for user {user}", user.UserName);
        return Ok(CreateResponseDto(gameState));
    }
    
    private static GameStateDto CreateResponseDto(GameState gameState)
    {
        return new GameStateDto(
            gameState.CurrentAct.Title,
            gameState.CurrentAct.Description ?? "",
            gameState.CurrentAct.ImagePath,
            gameState.CurrentAct.Choices.Select(c => new ChoiceMinimalDto(c.Text))
        );
    }

    private NotFoundResult StoryNotFound(int storyId)
    {
        logger.LogWarning(
            "Attempt to start game for non-existent story {storyId}", storyId);
        return NotFound();
    }

    private BadRequestResult HasNoGameState(AuthUser user)
    {
        logger.LogWarning(
            "Attempt to execute choice for {user} without existing game state",
            user.UserName);
        return BadRequest();
    }

    private BadRequestResult InvalidChoice(AuthUser user, int storyActId)
    {
        logger.LogWarning(
            "Invalid choice submitted for user: {user}, storyAct: {storyActId}",
            user.UserName, storyActId);
        return BadRequest();
    }
}