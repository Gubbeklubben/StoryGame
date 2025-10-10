using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoryGameMVC.Models;

[NotMapped]
public class GameState(int currentActId)
{
    // n independent Entity for now. Should be tied to a specific user.
    public int GameStateId { get; private set;}
    public int CurrentActId { get; set; } = currentActId;
    public StoryAct CurrentAct { get; set; } = null!;
    public Dictionary<string, bool> Environment { get; private set; } = new();

    public GameState(StoryAct currentAct) : this(currentAct.StoryActId) {}
}