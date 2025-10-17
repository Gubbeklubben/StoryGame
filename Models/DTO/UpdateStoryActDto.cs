namespace StoryGameMVC.Models.DTO;

public record UpdateStoryActDto(
    int StoryActId,
    string Title = "",
    string Description = "");