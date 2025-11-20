namespace api.Models;

public class GameState(
    int currentActId,
    string authUserId)
{
    public int GameStateId { get; private set;}
    public int CurrentActId { get; set; } = currentActId;
    public Act CurrentAct { get; set; } = null!;
    public readonly string AuthUserId = authUserId;
    public Dictionary<string, bool> Environment { get; private set; } = [];

    public GameState(
        Act currentAct,
        string authUserId) : this(currentAct.ActId, authUserId) {}
}