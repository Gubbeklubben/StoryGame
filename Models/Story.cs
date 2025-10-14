using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace StoryGameMVC.Models;

public class Story(string title)
{
    public int StoryId { get; private set; }  // private setter for EF Core
    [Required]
    public string Title { get; set; } = title;
    [MaxLength(2000)]  // Randomly chosen
    public string Description { get; set; } = string.Empty;
    
    public int? RootStoryActId { get; set; }
    public StoryAct? RootStoryAct { get; set; }
    public List<StoryAct> StoryActs { get; set; } = [];

    public Story() : this(string.Empty) // Parameterløs konstruktør for form submission
    {
        StoryActs = new List<StoryAct>();
    }
}