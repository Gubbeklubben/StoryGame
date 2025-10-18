namespace StoryGameMVC.ViewModels.Statement;

public class GotoStoryActViewModel(
    int storyActId,
    IEnumerable<(int StoryActId, string Title)> storyActs
) : StatementViewModelBase("GotoStoryAct")
{
    public int StoryActId = storyActId;
    public IEnumerable<(int StoryActId, string Title)> StoryActs = storyActs;
}