namespace StoryGameMVC.Models.Validation;

public record ValidationError(
    ErrorCode ErrorCode, string ErrorMessage, int? StoryActId);