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

        var story = await context.Stories.FindAsync(storyId);
        if (story == null)
            return NotFound();
        
        /* Explicitly load only root act. Story validation logic must
         * guarantee that any story allowed in the database has exactly one
         * root act.
         */
        var rootAct = await context.Entry(story)
            .Collection(s => s.StoryActs)
            .Query()
            .Where(act => act.IsRoot)
            .FirstOrDefaultAsync();

        // TODO: Get gameState associated with current user
        if (await context.GameStates.AnyAsync())
        {
            var gameState = await context.GameStates
                .FirstOrDefaultAsync(gs => gs.GameStateId > 0);
            
            gameState!.CurrentAct = rootAct!;
            gameState!.Environment.Clear();
            NotifyEnvironmentUpdate(gameState);
        }
        else
            await context.GameStates.AddAsync(new GameState(rootAct!));
        
        await context.SaveChangesAsync();
        
        return RedirectToAction(nameof(GetCurrentStoryAct));
    }

    [HttpPost]
    public async Task<IActionResult> SubmitChoice([FromForm] string text)
    {
        var gameState = await context.GameStates
            .Include(gs => gs.CurrentAct)
            .ThenInclude(act => act.Choices)
            .FirstOrDefaultAsync(gs => gs.GameStateId > 0);
        
        if (gameState == null)
            return RedirectToHome();

        var choice = gameState.CurrentAct.Choices
            .FirstOrDefault(choice => choice.Text == text);
        
        if (choice == null)
            return BadRequest();
        
        gameEngine.ExecuteChoice(choice, gameState);
        // Save the updated gameState
        NotifyEnvironmentUpdate(gameState);
        await context.SaveChangesAsync();
        
        // TODO: In memory storage for gameState between redirects?
        return RedirectToAction(nameof(GetCurrentStoryAct));
    }

    [HttpGet]
    public async Task<IActionResult> GetCurrentStoryAct()
    {
        var gameState = await context.GameStates
            .Include(gs => gs.CurrentAct)
            .ThenInclude(act => act!.Choices)
            .FirstOrDefaultAsync(gs => gs.GameStateId > 0);
        
        if (gameState == null)
            return RedirectToHome();
        
        return View("CurrentAct", gameState.CurrentAct);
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