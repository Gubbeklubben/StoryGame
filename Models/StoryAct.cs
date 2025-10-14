using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace StoryGameMVC.Models;

public class StoryAct(string title)
{
    public int StoryActId { get; private set; }  // private setter for EF Core
    public string Title { get; set; } = title;
    public string Description { get; set; } = string.Empty;
    public bool IsRoot { get; set; }  // Avoid circular dependencies with Story
    public ICollection<Choice> Choices { get; private set; } = [];

    public StoryAct() : this(string.Empty) {}
}