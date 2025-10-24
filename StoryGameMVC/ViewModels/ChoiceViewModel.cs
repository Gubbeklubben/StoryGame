using System.ComponentModel.DataAnnotations;

namespace StoryGameMVC.ViewModels;

public record ChoiceViewModel
{
    [Required(ErrorMessage = "Choice text is required.")]
    public string Text { get; init; } = string.Empty;

    public List<StatementViewModel> Statements { get; init; } = [];
}