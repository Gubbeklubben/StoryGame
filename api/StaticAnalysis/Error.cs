namespace api.StaticAnalysis;

public record Error(
    ErrorType ErrorType,
    string ErrorMessage,
    int? StoryActId,
    int? ChoiceId);