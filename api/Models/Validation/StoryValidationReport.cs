namespace StoryGameMVC.Models.Validation;

public record StoryValidationReport(
    int StoryId,
    bool IsStoryValid,
    IEnumerable<StoryValidationError> Errors);