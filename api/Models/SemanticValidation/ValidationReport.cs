namespace api.Models.SemanticValidation;

public record ValidationReport(IEnumerable<ValidationError> Errors)
{
    public bool IsStoryValid => !Errors.Any();
}