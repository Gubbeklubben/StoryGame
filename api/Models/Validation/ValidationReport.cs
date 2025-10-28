namespace StoryGameMVC.Models.Validation;

public record ValidationReport(
    int StoryId,
    int? StoryActId,
    int? ChoiceId,
    IEnumerable<ValidationError> Errors)
{
    public bool IsStoryValid => !Errors.Any();
}