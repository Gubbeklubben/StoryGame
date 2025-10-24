using System.ComponentModel.DataAnnotations;

namespace StoryGameMVC.ViewModels;

public record EditStoryViewModel
{
    public required int StoryId { get; init; }

    [Required(ErrorMessage = "Story title text is required.")]
    public required string Title { get; init; }

    [MaxLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
    public string? Description { get; init; }

    public IEnumerable<(int StoryActId, string Title)> StoryActs { get; set; } = [];
    public int? RootStoryActId { get; set; }
}