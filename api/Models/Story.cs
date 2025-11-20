namespace api.Models;

public class Story
{
    public int StoryId { get; init; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public int? RootActId { get; set; }
    public ICollection<Act> Acts { get; init; } = [];
}