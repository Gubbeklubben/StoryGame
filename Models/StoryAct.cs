using System.ComponentModel.DataAnnotations;

namespace StoryGameMVC.Models;

public class StoryAct(string title)
{
    public int StoryActId { get; private set; }  // private setter for EF Core
    [Required]
    public string Title { get; set; } = title;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;
    public ICollection<Link> Links { get; private set; } = new List<Link>();

    public StoryAct() : this(string.Empty) { } // Parameterløs konstruktør for form submission
}