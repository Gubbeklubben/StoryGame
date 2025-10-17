using StoryGameMVC.Models;

namespace StoryGameMVC.ViewModels;

public class EditStoryViewModel(
    int storyId,
    string title,
    string description,
    IEnumerable<(int, string)> storyActs,
    StoryAct? activeStoryAct = null)
{
    public readonly int StoryId = storyId;
    public readonly string Title = title;
    public readonly string Description = description;
    public readonly IEnumerable<(int, string)> StoryActs = storyActs;
    public readonly StoryAct? ActiveStoryAct = activeStoryAct;
}