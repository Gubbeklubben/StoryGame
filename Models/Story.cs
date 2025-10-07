namespace StoryGameMVC.Models;

public class Story
{
    public int StoryId { get; private set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? RootStoryActId { get; set; }
    public StoryAct? RootStoryAct { get; set; }
}