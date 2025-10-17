using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace StoryGameMVC.Models;

public class Story(
    string? title = null,
    string? description = null)
{
    public int StoryId { get; private set; }  // private setter for EF Core
    public string? Title { get; set; } = title;
    public string? Description { get; set; } = description;
    public ICollection<StoryAct> StoryActs { get; private set; } = [];
}