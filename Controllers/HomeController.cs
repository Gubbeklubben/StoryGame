using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoryGameMVC.DAL;
using StoryGameMVC.Models;

namespace StoryGameMVC.Controllers;

public class HomeController(
    IStoryRepository repository,
    ILogger<HomeController> logger) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await repository.GetAllStoriesAsync());
    }
    

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    
}