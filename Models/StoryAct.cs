namespace StoryGameMVC.Models;

public class StoryAct
{
    public int StoryActId { get; private set; }  // private setter for EF Core
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsRoot { get; set; }  // Avoid circular dependencies with Story
    public ICollection<Choice> Choices { get; private set; } = [];
    
    public int StoryId { get; set; }  // Foreign key to Story
    public Story? Story { get; set; }  // Navigation property to Story
}