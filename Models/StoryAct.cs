using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace StoryGameMVC.Models;

public class StoryAct(
    string title,
    string? description = null)
{
    public int StoryActId { get; private set; }  // private setter for EF Core
    public string Title { get; set; } = title;
    public string? Description { get; set; } = description;
    public bool IsRoot { get; set; }  // Avoid circular dependencies with Story
    public ICollection<Choice> Choices { get; private set; } = [];
}