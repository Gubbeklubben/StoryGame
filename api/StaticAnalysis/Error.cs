namespace api.StaticAnalysis;

public record Error(
    ErrorType ErrorType,
    string ErrorMessage,
    int? ActId = null,
    int? ChoiceId = null,
    int? StmtIndex = null,
    IEnumerable<int>? Path = null);