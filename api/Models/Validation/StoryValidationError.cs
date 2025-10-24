namespace StoryGameMVC.Models.Validation;

public record StoryValidationError(
    ErrorCode ErrorCode, string ErrorMessage, int? StoryActId);