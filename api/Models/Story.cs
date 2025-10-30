namespace StoryGameMVC.Models;

public class Story
{
    public int StoryId { get; private set; }  // private setter for EF Core
    public required string Title { get; set; }
    public string? Description { get; set; }
    public int? RootStoryActId { get; set; } // We store only the id to avoid a circular navigation property. Nullable until a root is set.
    public ICollection<StoryAct> StoryActs { get; set; } = [];
}