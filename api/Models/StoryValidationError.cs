namespace StoryGameMVC.Models;

public record StoryValidationError(int? StoryActId, string ErrorMessage);