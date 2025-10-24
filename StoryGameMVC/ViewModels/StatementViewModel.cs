using System.ComponentModel.DataAnnotations;

namespace StoryGameMVC.ViewModels;

public record StatementViewModel : IValidatableObject
{
    public string? Type { get; set; }

    // AssignVariable properties
    public string? VariableName { get; set; } = string.Empty;
    public bool VariableValue { get; set; } = true;

    // GotoStoryAct properties
    public int TargetStoryActId { get; set; } = 0;
    public int StoryId { get; set; }
    public IEnumerable<(int StoryActId, string Title)> StoryActs { get; set; } = [];

    // IfElse properties
    public string? ConditionVariable { get; set; } = string.Empty;
    public List<StatementViewModel> IfBranch { get; set; } = [];
    public List<StatementViewModel> ElseBranch { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        switch (Type)
        {
            case "AssignVariable":
                if (string.IsNullOrWhiteSpace(VariableName))
                {
                    yield return new ValidationResult(
                        "Please enter a variable name.",
                        new[] { nameof(VariableName) });
                }
                break;

            case "GotoStoryAct":
                if (TargetStoryActId <= 0)
                {
                    yield return new ValidationResult(
                        "Please select a target story act.",
                        new[] { nameof(TargetStoryActId) });
                }
                break;

            case "IfElse":
                if (string.IsNullOrWhiteSpace(ConditionVariable))
                {
                    yield return new ValidationResult(
                        "Please enter a condition variable.",
                        new[] { nameof(ConditionVariable) });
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
                    new[] { nameof(Type) });
                break;

            default:
                yield return new ValidationResult($"Unknown statement type: {Type}");
                break;
        }
    }
}
