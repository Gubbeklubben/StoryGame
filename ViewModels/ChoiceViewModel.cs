using StoryGameMVC.ViewModels.Statement;

namespace StoryGameMVC.ViewModels;

public class ChoiceViewModel (
    string text,
    List<StatementViewModelBase> statements
)
{
    public string Text = text;
    public List<StatementViewModelBase> Statements = statements;
}