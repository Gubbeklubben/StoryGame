namespace StoryGameMVC.Models;

public class GameState(int currentActId)
{
    // Independent Entity for now. Should be tied to a specific user.
    public int GameStateId { get; private set;}
    public int CurrentActId { get; set; } = currentActId;
    public StoryAct CurrentAct { get; set; } = null!;
    public Dictionary<string, bool> Environment { get; private set; } = new();

    public GameState(StoryAct currentAct) : this(currentAct.StoryActId) {}
}