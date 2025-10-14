namespace StoryGameMVC.Models;

public record StoryValidationReport(
    int StoryId,
    bool IsPublishable,
    IEnumerable<StoryValidationError> Errors);