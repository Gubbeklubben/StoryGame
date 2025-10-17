namespace StoryGameMVC.ViewModels;

public class EditStoryViewModel(
    int storyId,
    string title,
    string description,
    IEnumerable<(int StoryActId, string Title)> storyActs
)
{
    public readonly int StoryId = storyId;
    public readonly string Title = title;
    public readonly string Description = description;
    public readonly IEnumerable<(int StoryActId, string Title)> StoryActs = storyActs;
}