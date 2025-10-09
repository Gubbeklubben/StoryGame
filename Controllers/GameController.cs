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
            .FirstOrDefault(s => s.Title.Equals("Dummy"));
        
        if (story == null)
            return NotFound();
        
        return View("StoryAct", story.RootStoryAct);
    }

    [HttpPost]
    public IActionResult NextStoryAct([FromForm] int linkId)
    {
        var link = context.Links
            .Include(link => link.Branches)
            .ThenInclude(branch => branch.Destination)
            .ThenInclude(dest => dest!.Links)
            .FirstOrDefault(l => l.LinkId == linkId);

        if (link == null)
            return NotFound();
        
        return View("StoryAct", link.Branches.First(_ => true).Destination);
    }
}