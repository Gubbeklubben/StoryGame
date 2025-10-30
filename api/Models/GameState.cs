using System.Text;

namespace api.Models;

public class GameState(int currentActId)
{
    // Independent Entity for now. Should be tied to a specific user.
    public int GameStateId { get; private set;}
    public int CurrentActId { get; set; } = currentActId;
    public StoryAct CurrentAct { get; set; } = null!;
    public Dictionary<string, bool> Environment { get; private set; } = [];

    public GameState(StoryAct currentAct) : this(currentAct.StoryActId) {}

    public override string ToString()
    {
        var builder = new StringBuilder("GameState {");
        builder.Append($"\n    $GameStateId: {GameStateId}");
        builder.Append($"\n    $CurrentActId: {CurrentActId}");
        builder.Append($"\n    $CurrentAct: {CurrentAct}");
        builder.Append($"\n    $Environment: {Environment}");
        return builder.ToString();
    }
}