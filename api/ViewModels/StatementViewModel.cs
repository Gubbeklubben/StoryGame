using System.ComponentModel.DataAnnotations;

namespace StoryGameMVC.ViewModels;

public record StatementViewModel : IValidatableObject
{
    public string? Type { get; init; }

    // AssignVariable properties
    public string? VariableName { get; init; } = string.Empty;
    public bool VariableValue { get; init; } = true;

    // GotoStoryAct properties
    public int TargetStoryActId { get; init; }
    public int StoryId { get; init; }
    public IEnumerable<(int StoryActId, string Title)> StoryActs { get; init; } = [];

    // IfElse properties
    public string? ConditionVariable { get; init; } = string.Empty;
    public List<StatementViewModel> IfBranch { get; init; } = [];
    public List<StatementViewModel> ElseBranch { get; init; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        switch (Type)
        {
            case "AssignVariable":
                if (string.IsNullOrWhiteSpace(VariableName))
                {
                    yield return new ValidationResult(
                        "Please enter a variable name.",
                        [nameof(VariableName)]);
                }
                break;

            case "GotoStoryAct":
                if (TargetStoryActId <= 0)
                {
                    yield return new ValidationResult(
                        "Please select a target story act.",
                        [nameof(TargetStoryActId)]);
                }
                break;

            case "IfElse":
                if (string.IsNullOrWhiteSpace(ConditionVariable))
                {
                    yield return new ValidationResult(
                        "Please enter a condition variable.",
                        [nameof(ConditionVariable)]);
                }

                // Validate nested statements
                foreach (var nested in IfBranch.SelectMany(s => s.Validate(validationContext)))
                    yield return nested;

                foreach (var nested in ElseBranch.SelectMany(s => s.Validate(validationContext)))
                    yield return nested;

                break;

            case null:
            case "":
                yield return new ValidationResult(
                    "Please select a statement type.",
                    [nameof(Type)]);
                break;

            default:
                yield return new ValidationResult($"Unknown statement type: {Type}");
                break;
        }
    }
}
