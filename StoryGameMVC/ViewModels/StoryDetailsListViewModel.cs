namespace StoryGameMVC.ViewModels;

public class StoryDetailsListViewModel(
    int storyId,
    IEnumerable<(int StoryActId, string Title)> storyActs,
    int? activeStoryActId = null,
    int? rootStoryActId = null
)
{
    public readonly int StoryId = storyId;
    public readonly IEnumerable<(int StoryActId, string Title)> StoryActs = storyActs;
    public readonly int? ActiveStoryActId = activeStoryActId;
    public readonly int? RootStoryActId = rootStoryActId;
}