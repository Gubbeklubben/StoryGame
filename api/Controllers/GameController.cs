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
    UserManager<User> userManager,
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

        if (story.RootActId == 0)
            throw new InvalidStoryException($"Story '{story.Title}' has no root act.");
        
        var rootAct = await storyRepo.FindAct(
            story.RootActId, includeChoices: true);
        
        if (rootAct == null)
            return RootActNotFound(storyId, story.RootActId);
        
        var gameState = await gameStateRepo.FindByUserId(user.Id);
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
        
        var gameState = await gameStateRepo.FindByUserId(user.Id, includeAct: true);
        if (gameState == null)
            return HasNoGameState(user);
        
        var choice = gameState.CurrentAct.Choices
            .FirstOrDefault(choice => choice.Text == dto.Text);

        if (choice == null)
            return BadChoice(user, gameState.CurrentAct.ActId);

        /* Any work below that is not executing choice or updating game state
         * is part of a temporary hack to compensate for the fact that it is
         * currently possible to play invalid stories.
         */
        var prevAct = gameState.CurrentAct;
        gameEngine.Execute(choice.Statements, gameState);
        
        var nextAct = await storyRepo.FindAct(gameState.CurrentActId);
        
        if (nextAct == null || nextAct.ActId == prevAct.ActId
                            || nextAct.StoryId != prevAct.StoryId)
            throw new InvalidStoryException(
                $"Invalid or missing goto act in choice '{choice.Text}'.");
                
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
        
        var gameState = await gameStateRepo.FindByUserId(user.Id, includeAct: true);
        if (gameState != null)
            return Ok(CreateResponseDto(gameState));
        
        logger.LogWarning("Could not find game state for user {user}", user.UserName);
        return NotFound();
    }

    private async Task<ActionResult<GameStateDto>> CreateGameState(
        Act rootAct,
        User user)
    {
        var gameState = new GameState(rootAct, user.Id);
        await gameStateRepo.AddGameState(gameState);
        logger.LogInformation("Created game state for user {user}", user.UserName);
        return Ok(CreateResponseDto(gameState));
    }

    private async Task<ActionResult<GameStateDto>> ResetGameState(
        GameState gameState,
        Act rootAct,
        User user)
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
    
    private NotFoundObjectResult RootActNotFound(int storyId, int? actId)
    {
        const string title = "Failed to start game";
        var detail = $"Root with actId {actId} not found for story {storyId}";
        logger.LogWarning("{title}: {detail}", title, detail);
        
        return NotFound(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = title,
            Detail = detail,
            Instance = HttpContext.Request.Path
        });
    }

    private BadRequestObjectResult HasNoGameState(User user)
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

    private BadRequestObjectResult BadChoice(User user, int actId)
    {
        const string title = "Bad choice";
        var detail = $"Bad choice submitted for user {user.UserName}, act {actId}";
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