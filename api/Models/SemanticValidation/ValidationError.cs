namespace api.Models.SemanticValidation;

public record ValidationError(
    ErrorCode ErrorCode,
    string ErrorMessage,
    int? StoryActId,
    int? ChoiceId);