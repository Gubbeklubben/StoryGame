using System.ComponentModel.DataAnnotations;

namespace StoryGameMVC.ViewModels;

public record StatementViewModel
{
    public required string Type { get; init; }

    // AssignVariable properties.
    [Required(ErrorMessage = "Please enter a variable name.")]
    public string VariableName { get; set; } = string.Empty;
    public bool VariableValue { get; set; } = true;

    // GotoStoryAct properties.
    [Required(ErrorMessage = "Please select a target story act.")]
    public int TargetStoryActId { get; set; }
    public int StoryId { get; set; }
    public IEnumerable<(int StoryActId, string Title)> StoryActs { get; set; } = [];

    // IfElse properties.
    // Condition is a string rather than Expression for simplicity.
    // There seems to be little reason to allow static literals as conditions.
    [Required(ErrorMessage = "Please enter a variable name.")]
    public string ConditionVariable { get; set; } = string.Empty;
    public List<StatementViewModel> IfBranch { get; set; } = [];
    public List<StatementViewModel> ElseBranch { get; set; } = [];
}