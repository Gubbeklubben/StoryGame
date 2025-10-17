namespace StoryGameMVC.ViewModels;

public class StoryDetailsListViewModel(
    int storyId,
    IEnumerable<(int StoryActId, string Title)> storyActs
)
{
    public readonly int StoryId = storyId;
    public readonly IEnumerable<(int StoryActId, string Title)> StoryActs = storyActs;
}