namespace StoryGameMVC.ViewModels;

public record StoryDetailsViewModel (
    int StoryId,
    IEnumerable<(int StoryActId, string Title)> StoryActs
);
