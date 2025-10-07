namespace StoryGameMVC.Models;

public class StoryAct
{
    public int StoryActId { get; private set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ICollection<Link> Links { get; private set; } = new List<Link>();
}