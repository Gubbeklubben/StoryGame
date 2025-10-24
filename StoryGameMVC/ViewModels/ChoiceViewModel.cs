using System.ComponentModel.DataAnnotations;

namespace StoryGameMVC.ViewModels;

public record ChoiceViewModel
{
    public required int ChoiceId { get; init; }

    [Required(ErrorMessage = "Choice text is required.")]
    public required string Text { get; init; }

    public required List<StatementViewModel> Statements { get; init; } = [];
}