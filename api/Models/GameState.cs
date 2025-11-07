namespace api.Models;

public class GameState(
    int currentActId,
    string authUserId)
{
    public int GameStateId { get; private set;}
    public int CurrentActId { get; set; } = currentActId;
    public StoryAct CurrentAct { get; set; } = null!;
    public readonly string AuthUserId = authUserId;
    public Dictionary<string, bool> Environment { get; private set; } = [];

    public GameState(
        StoryAct currentAct,
        string authUserId) : this(currentAct.StoryActId, authUserId) {}
}