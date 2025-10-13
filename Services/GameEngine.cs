using StoryGameMVC.Models;

namespace StoryGameMVC.Services;

/* A tree walk interpreter that executes player choices.
 * Evaluates expressions depending on the game state, and executes
 * statements that modify the game state.
 */
public class GameEngine :
    IGameEngine,
    Statement.IVoidVisitor,
    Expression.IVisitor<bool>
{
    private GameState? _gameState;
    
    public void ExecuteChoice(Choice choice, GameState gameState)
    {
        _gameState = gameState;
        Execute(choice.Statements);
        _gameState = null;
    }

    private void Execute(IEnumerable<Statement> statements)
    {
        foreach (var stmt in statements)
            Execute(stmt);
    }

    private void Execute(Statement stmt)
    {
        stmt.Accept(this);
    }

    private bool Evaluate(Expression expr)
    {
        return expr.Accept(this);
    }

    public void VisitAssignVariable(Statement.AssignVariable stmt)
    {
        _gameState!.Environment[stmt.Name] = Evaluate(stmt.Value);
    }

    public void VisitGotoStoryAct(Statement.GotoStoryAct stmt)
    {
        _gameState!.CurrentActId = stmt.StoryActId;
    }

    public void VisitIfElse(Statement.IfElse stmt)
    {
        Execute(Evaluate(stmt.Condition) ? stmt.IfBranch : stmt.ElseBranch);
    }

    public bool VisitLiteral(Expression.Literal expr)
    {
        return expr.Value;
    }

    public bool VisitVariable(Expression.Variable expr)
    {
        try { return _gameState!.Environment[expr.Name]; }
        catch (KeyNotFoundException) { return false; }
    }
}