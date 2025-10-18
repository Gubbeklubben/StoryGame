namespace StoryGameMVC.ViewModels.Statement;

public class IfElseViewModel(
    string conditionVariable,
    IEnumerable<StatementViewModelBase> ifBranch,
    IEnumerable<StatementViewModelBase> elseBranch) : StatementViewModelBase("IfElse")
{
    // Slight simplification of IfElse class. There's no reason to allow conditions that are static literals.
    public string ConditionVariable = conditionVariable;
    public List<StatementViewModelBase> IfBranch = [.. ifBranch];
    public List<StatementViewModelBase> ElseBranch = [.. elseBranch];
}