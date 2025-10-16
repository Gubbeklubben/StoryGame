using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoryGameMVC.Models;
using StoryGameMVC.Services;
using StoryGameMVC.DAL;

namespace StoryGameMVC.Controllers;

public class GameController(
    IStoryRepository storyRepository,
    IGameStateRepository gameStateRepository,
    IGameEngine gameEngine,
    ILogger<GameController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> StoryList()
    {
        var stories = await storyRepository.GetAllStoriesAsync();
        return View(stories);
    }

    [HttpPost]
    public async Task<IActionResult> StartGame(int storyId)
    {
        if (storyId == 0)
            return RedirectToHome();

        var story = await storyRepository.FindStoryAsync(storyId);
        if (story == null)
            return NotFound();

        var rootAct = await storyRepository.GetRootStoryActAsync(story);
        var gameState = await gameStateRepository.GetGameStateAsync();

        if (gameState == null)
            await gameStateRepository.AddGameStateAsync(new GameState(rootAct));
        else
        {
            gameState.CurrentAct = rootAct;
            gameState.Environment.Clear();
            await gameStateRepository.UpdateGameStateAsync(gameState);
        }
        return RedirectToAction(nameof(GetCurrentStoryAct));
    }
    

    [HttpPost]
    public async Task<IActionResult> SubmitChoice([FromForm] string text)
    {
        var gameState = await gameStateRepository.GetGameStateWithStoryActAsync();
        
        if (gameState == null)
            return RedirectToHome();

        var choice = gameState.CurrentAct.Choices
            .FirstOrDefault(choice => choice.Text == text);
        
        if (choice == null)
            return BadRequest();
        
        gameEngine.ExecuteChoice(choice, gameState);
        await gameStateRepository.UpdateGameStateAsync(gameState);
        
        // TODO: In memory storage for gameState between redirects?
        return RedirectToAction(nameof(GetCurrentStoryAct));
    }

    [HttpGet]
    public async Task<IActionResult> GetCurrentStoryAct()
    {
        var gameState = await gameStateRepository.GetGameStateWithStoryActAsync();
        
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
}