using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StoryGameMVC.DAL;
using StoryGameMVC.ViewModels;

namespace StoryGameMVC.Controllers;

public class HomeController(IStoryRepository repository) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await repository.GetAllStoriesAsync());
    }    

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var viewModel = new ErrorViewModel(
            requestId: Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            HttpContext.Items["errorMessage"] as string
        );
        return View(viewModel);
    }
    
}