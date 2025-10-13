using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoryGameMVC.Models;
using StoryGameMVC.Services;

namespace StoryGameMVC.Controllers;

public class GameController(
    AppDbContext context,
    IGameEngine gameEngine,
    ILogger<GameController> logger) : Controller
{
    [HttpPost]
    public async Task<IActionResult> StartGame(int storyId)
    {
        if (storyId == 0)
            return RedirectToHome();
        
        var story = await context.Stories
            .Include(story => story.RootStoryAct)
            .ThenInclude(act => act!.Links)
            .FirstOrDefaultAsync(s => s.StoryId == storyId);
        
        if (story?.RootStoryAct == null)
            return NotFound();

        // TODO: Associate GameState's with current user
        if (await context.GameStates.AnyAsync())
        {
            var gameState = await context.GameStates
                .FirstOrDefaultAsync(gs => gs.GameStateId > 0);
            
            gameState!.CurrentAct = story.RootStoryAct;
            gameState!.Environment.Clear();
            NotifyEnvironmentUpdate(gameState);
        }
        else
            await context.GameStates.AddAsync(new GameState(story.RootStoryAct));
        
        await context.SaveChangesAsync();
        
        return RedirectToAction(nameof(GetCurrentState));
    }

    [HttpPost]
    public async Task<IActionResult> FollowLink([FromForm] int linkId)
    {
        /* Viewing choices more directly like code to be executed in/on the
         * current GameState, and serialize tiny AST's to json, would
         * also spare us the following nasty includes.
         */
        var gameState = await context.GameStates
            .Include(gs => gs.CurrentAct)
            .ThenInclude(act => act.Links)
            .ThenInclude(l => l.DefaultDestination)
            .Include(gs => gs.CurrentAct)
            .ThenInclude(act => act.Links)
            .ThenInclude(l => l.OnFalseDestination)
            .Include(gs => gs.CurrentAct)
            .ThenInclude(act => act.Links)
            .ThenInclude(l => l.Condition)
            .Include(gs => gs.CurrentAct)
            .ThenInclude(act => act.Links)
            .ThenInclude(l => l.DefaultSideEffects)
            .FirstOrDefaultAsync(gs => gs.GameStateId > 0);
        
        if (gameState == null)
            return RedirectToHome();

        var link = gameState.CurrentAct!.Links
            .FirstOrDefault(l => l.LinkId == linkId);
        
        if (link == null)
            return BadRequest();

        // The following line throws if an unfulfilled condition redirects nowhere
        gameEngine.FollowLink(link, gameState);
        NotifyEnvironmentUpdate(gameState);
        await context.SaveChangesAsync();
        
        return RedirectToAction(nameof(GetCurrentState));
    }

    [HttpGet]
    public async Task<IActionResult> GetCurrentState()
    {
        var gameState = await context.GameStates
            .Include(gs => gs.CurrentAct)
            .ThenInclude(act => act!.Links)
            .FirstOrDefaultAsync(gs => gs.GameStateId > 0);
        
        if (gameState == null)
            return RedirectToHome();
        
        return View(gameState);
    }

    [HttpGet]
    public IActionResult ExitGame()
    {
        return RedirectToHome();
    }

    private RedirectToActionResult RedirectToHome()
    {
        return  RedirectToAction(nameof(Index), controllerName: "Home");
    }

    // EF Core does not automatically detect Dictionary modifications
    private void NotifyEnvironmentUpdate(GameState gameState)
    {
        context.Entry(gameState).Property(gs => gs.Environment).IsModified = true;
    }
}