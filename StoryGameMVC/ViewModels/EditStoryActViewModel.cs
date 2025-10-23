using System.ComponentModel.DataAnnotations;

namespace StoryGameMVC.ViewModels;

public record EditStoryActViewModel
{
    public required int StoryId { get; init; }
    public required int StoryActId { get; init; }
    
    [Required(ErrorMessage = "Story act title text is required.")]
    public required string Title { get; init; }

    [MaxLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
    public string? Description { get; init; }

    public required List<ChoiceViewModel> Choices { get; init; } = [];

    public IEnumerable<(int StoryActId, string Title)> StoryActs { get; init; } = [];
    public int? RootStoryActId { get; init; }
}