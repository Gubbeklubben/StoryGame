using System.ComponentModel.DataAnnotations.Schema;

namespace StoryGameMVC.Models;

[NotMapped]
public class GameState
{
    public int CurrentActId { get; set; }
    public StoryAct CurrentAct { get; private set; } = null!;
    public Dictionary<string, bool> Environment { get; private set; } = new();
}