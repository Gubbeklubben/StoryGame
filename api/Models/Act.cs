namespace api.Models;

public class Act
{
    public int ActId { get; init; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public string? ImagePath { get; set; } // Image path relative to wwwroot
    public IList<Choice> Choices { get; init; } = [];
    public int StoryId { get; init; }  // Foreign key to Story
}