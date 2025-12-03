using api.Models;

namespace api.StaticAnalysis;

public record Problem(
    ProblemType Type,
    string Description,
    int? ActId = null,
    int? ChoiceId = null)
{
    public string Title => Type.NameToTitleCase();
}