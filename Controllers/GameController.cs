using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoryGameMVC.Models;

namespace StoryGameMVC.Controllers;

public class GameController(AppDbContext context) : Controller
{
    public IActionResult NewGame()
    {
        var story = context.Stories
            .Include(story => story.RootStoryAct)
            .ThenInclude(act => act!.Links)
            .FirstOrDefault(s => s.StoryId == 1);
        
        if (story == null)
            return NotFound();
        
        return View("StoryAct", story.RootStoryAct);
    }

    [HttpPost]
    public IActionResult NextStoryAct([FromForm] int linkId)
    {
        var link = context.Links
            .Include(link => link.Condition)
            .Include(link => link.DefaultDestination)
            .ThenInclude(dest => dest!.Links)
            .Include(link => link.ConditionalDestination)
            .ThenInclude(dest => dest!.Links)
            .FirstOrDefault(link => link.LinkId == linkId);

        if (link == null)
            return NotFound();
        
        return View("StoryAct", link.DefaultDestination);
    }
}