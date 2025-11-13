using api.DAL;
using api.DTO.Request;
using api.DTO.Response;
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
            return HasNoRootAct(storyId);
        
        var rootAct = await storyRepo.FindStoryAct(
            story.RootStoryActId.Value, includeChoices: true);
        
        if (rootAct == null)
            return RootActNotFound(storyId, story.RootStoryActId);
        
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
                
        gameEngine.Execute(choice.Statements, gameState);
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
        if (gameState != null)
            return Ok(CreateResponseDto(gameState));
        
        logger.LogWarning("Could not find game state for user {user}", user.UserName);
        return NotFound();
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

    private NotFoundObjectResult StoryNotFound(int storyId)
    {
        const string title = "Failed to start game";
        var detail = $"Story with storyId {storyId} not found";
        logger.LogWarning("{title}: {detail}", title, detail);
        
        return NotFound(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = title,
            Detail = detail,
            Instance = HttpContext.Request.Path
        });
    }
    
    private NotFoundObjectResult RootActNotFound(int storyId, int? storyActId)
    {
        const string title = "Failed to start game";
        var detail = $"Root with storyActId {storyActId} not found for story {storyId}";
        logger.LogWarning("{title}: {detail}", title, detail);
        
        return NotFound(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = title,
            Detail = detail,
            Instance = HttpContext.Request.Path
        });
    }

    private BadRequestObjectResult HasNoRootAct(int storyId)
    {
        const string title = "No root act";
        var detail = $"Can not start game for story {storyId} with no root act";
        logger.LogWarning("{title}: {detail}", title, detail);
        
        return BadRequest(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = title,
            Detail = detail,
            Instance = HttpContext.Request.Path
        });
    }

    private BadRequestObjectResult HasNoGameState(AuthUser user)
    {
        const string title = "No game state";
        var detail = $"Can not execute choice for user {user.UserName} with no game state";
        logger.LogWarning("{title}: {detail}", title, detail);
        
        return BadRequest(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = title,
            Detail = detail,
            Instance = HttpContext.Request.Path
        });
    }

    private BadRequestObjectResult InvalidChoice(AuthUser user, int storyActId)
    {
        const string title = "Invalid choice";
        var detail = $"Invalid choice submitted for user {user.UserName}, storyAct {storyActId}";
        logger.LogWarning("{title}: {detail}", title, detail);
        
        return BadRequest(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = title,
            Detail = detail,
            Instance = HttpContext.Request.Path
        });
    }
}