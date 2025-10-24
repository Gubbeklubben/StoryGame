namespace StoryGameMVC.Models.Validation;

public record StoryValidationReport(
    int StoryId,
    IEnumerable<StoryValidationError> Errors)
{
    public bool IsStoryValid => !Errors.Any();
}