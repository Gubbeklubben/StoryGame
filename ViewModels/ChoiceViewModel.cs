namespace StoryGameMVC.ViewModels;

public record ChoiceViewModel
{
    public required string Text { get; init; }
    public required List<StatementViewModel> Statements { get; init; }
}