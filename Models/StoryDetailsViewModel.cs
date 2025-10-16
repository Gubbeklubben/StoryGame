namespace StoryGameMVC.Models;

public record StoryDetailsViewModel(
    int StoryId,
    IEnumerable<(int, string)> StoryActs);
