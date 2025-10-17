using StoryGameMVC.Models;

namespace StoryGameMVC.ViewModels;

public enum StoryActState
{
    NoneSelected,
    Create,
    Update,
}

public class EditStoryViewModel(
    int storyId,
    string title,
    string description,
    IEnumerable<(int, string)> storyActs,
    StoryActState storyActState = StoryActState.NoneSelected,
    StoryAct? selectedStoryAct = null)
{
    public readonly int StoryId = storyId;
    public readonly string Title = title;
    public readonly string Description = description;
    public readonly IEnumerable<(int, string)> StoryActs = storyActs;
    public readonly StoryActState StoryActState = storyActState;
    public readonly StoryAct? SelectedStoryAct = selectedStoryAct;
}