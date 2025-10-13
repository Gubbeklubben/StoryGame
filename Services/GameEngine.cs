using StoryGameMVC.Models;

namespace StoryGameMVC.Services;

// As long as it is possible, but considered invalid, I prefer to throw an exc
public class MissingOnFalseDestinationException(int linkId) : Exception(
        $"Link with LinkId {linkId} redirects nowhere on unfulfilled condition"
    );

public class GameEngine : IGameEngine
{
    public void FollowLink(Link link, GameState gameState)
    {
        if (link.Condition != null && !Evaluate(link.Condition, gameState.Environment))
            gameState.CurrentAct = link.OnFalseDestination
                   ?? throw new MissingOnFalseDestinationException(link.LinkId);
        
        Execute(link.DefaultSideEffects, gameState.Environment);
        gameState.CurrentAct = link.DefaultDestination;
    }

    private static bool Evaluate(
        Condition condition,
        Dictionary<string, bool> environment)
    {
        try { return environment[condition.Name]; }
        catch (KeyNotFoundException) { return false; }
    }

    private static void Execute(
        IEnumerable<VariableAssignment> statements,
        Dictionary<string, bool> environment)
    {
        foreach (var stmt in statements)
            environment[stmt.Name] = stmt.Value;
    }
}