namespace StoryGameMVC.ViewModels.Statement;

public class AssignVariableViewModel(
    string variableName,
    string variableValue
) : StatementViewModelBase("AssignVariable")
{
    public string VariableName = variableName;
    public string VariableValue = variableValue;
}