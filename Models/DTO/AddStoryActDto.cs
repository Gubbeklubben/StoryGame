namespace StoryGameMVC.Models.DTO;

public record AddStoryActDto(
    int  StoryId,
    string Title = "",
    string Description = "");