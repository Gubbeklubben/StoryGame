using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace StoryGameMVC.Models;

public class Story(string title)
{
    public int StoryId { get; private set; }  // private setter for EF Core
    public string Title { get; set; } = title;
    public string Description { get; set; } = string.Empty;
    public List<StoryAct> StoryActs { get; set; } = [];

    public Story() : this(string.Empty) {}
}