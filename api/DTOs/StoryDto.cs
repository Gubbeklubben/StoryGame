namespace StoryGameMVC.DTOs;

public record StoryDto(
    int StoryId,
    string Title,
    string? Description
);