namespace StoryGameMVC.ViewModels;

public class EditStoryActViewModel(
    int storyId,
    int storyActId,
    string title,
    string description,
    IEnumerable<(int StoryActId, string Title)> storyActs,
    List<ChoiceViewModel> choices)
{
    public readonly int StoryId = storyId;
    public readonly int StoryActId = storyActId;
    public readonly string Title = title;
    public readonly string Description = description;
    public readonly IEnumerable<(int StoryActId, string Title)> StoryActs = storyActs;
    public readonly List<ChoiceViewModel> Choices = choices;
}