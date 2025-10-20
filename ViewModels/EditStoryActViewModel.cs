namespace StoryGameMVC.ViewModels;

public record EditStoryActViewModel
{
    public required int StoryId { get; init; }
    public required int StoryActId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IEnumerable<(int StoryActId, string Title)> StoryActs { get; init; }
    public required List<ChoiceViewModel> Choices { get; init; }
}