namespace StoryGameMVC.ViewModels.Statement;

public class GotoStoryActViewModel(
    int targetStoryActId,
    IEnumerable<(int StoryActId, string Title)> storyActs
) : StatementViewModelBase("GotoStoryAct")
{
    public int TargetStoryActId = targetStoryActId;
    public IEnumerable<(int StoryActId, string Title)> StoryActs = storyActs;
}