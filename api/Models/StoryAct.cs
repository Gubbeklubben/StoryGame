namespace api.Models;

public class StoryAct
{
    public int StoryActId { get; init; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public string? ImagePath { get; set; } // Image path relative to wwwroot
    public IList<Choice> Choices { get; set; } = [];

    public int StoryId { get; set; }  // Foreign key to Story
}