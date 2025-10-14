using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace StoryGameMVC.Models;

public class StoryAct(string title)
{
    public int StoryActId { get; private set; }  // private setter for EF Core
    [Required]
    public string Title { get; set; } = title;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;
    
    public bool IsRoot { get; set; }  // Avoid circular dependencies with Story
    public ICollection<Choice> Choices { get; private set; } = new Collection<Choice>();
    public ICollection<Link> Links { get; private set; } = new List<Link>();

    public StoryAct() : this(string.Empty) { } // Parameterløs konstruktør for form submission
}