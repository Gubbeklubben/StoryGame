namespace StoryGameMVC.ViewModels;

public record ChoiceViewModel
{
    public required int ChoiceId { get; init; }
    public required string Text { get; init; }
    public required List<StatementViewModel> Statements { get; init; }
}