namespace StoryGameMVC.Models;

public class StoryAct
{
    public int StoryActId { get; private set; }  // private setter for EF Core
    public required string Title { get; set; }
    public string? Description { get; set; }
    public string? ImagePath { get; set; } // Image path relative to wwwroot
    public bool IsRoot { get; set; }  // Avoid circular dependencies with Story
    public ICollection<Choice> Choices { get; set; } = [];
    
    public int StoryId { get; set; }  // Foreign key to Story
    public Story? Story { get; set; }  // Navigation property to Story
}