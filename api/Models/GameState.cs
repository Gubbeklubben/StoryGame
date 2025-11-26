namespace api.Models;

public class GameState(
    int currentActId,
    string userId)
{
    public int GameStateId { get; private set;}
    public int CurrentActId { get; set; } = currentActId;
    public Act CurrentAct { get; set; } = null!;
    public readonly string UserId = userId;
    public Dictionary<string, bool> Environment { get; private set; } = [];

    public GameState(
        Act currentAct,
        string userId) : this(currentAct.ActId, userId) {}
}