namespace api.StaticAnalysis;

public record Result(IEnumerable<Error> Errors)
{
    public bool IsStoryValid => !Errors.Any();
}