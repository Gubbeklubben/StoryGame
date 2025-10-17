namespace StoryGameMVC.Models;

public class Story
{
    public int StoryId { get; private set; }  // private setter for EF Core
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ICollection<StoryAct> StoryActs { get; private set; } = [];
}