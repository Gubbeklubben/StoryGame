using api.Models;

namespace api.Services;

/* A tree walk interpreter that executes player choices.
 * 
 * Implements a mini-language of boolean variables, if-else,
 * and goto story act statements, with a single scope tied to the
 * current game. Any imaginable variable implicitly pre-exists
 * in the scope with the value of false.
 *
 * Creativity and the complexity of enabling UI support are the
 * main limiting factors wrt expanding the language.
 */
public class GameEngine :
    IGameEngine,
    Statement.IVoidVisitor,
    Expression.IVisitor<bool>
{
    private GameState? _gameState;
    private bool _stopExecution;
    
    public void Execute(IEnumerable<Statement> statements, GameState gameState)
    {
        _gameState = gameState;
        Execute(statements);
        _gameState = null;
    }

    private void Execute(IEnumerable<Statement> statements)
    {
        foreach (var stmt in statements)
        {
            if (_stopExecution)
                break;
            
            Execute(stmt);
        }
    }

    private void Execute(Statement stmt)
    {
        stmt.Accept(this);
    }

    private bool Evaluate(Expression expr)
    {
        return expr.Accept(this);
    }

    public void VisitAssignVariable(AssignVariable stmt)
    {
        _gameState!.Environment[stmt.Name] = Evaluate(stmt.Value);
    }

    public void VisitGotoStoryAct(GotoStoryAct stmt)
    {
        _gameState!.CurrentActId = stmt.StoryActId;
        _stopExecution = true;
    }

    public void VisitIfElse(IfElse stmt)
    {
        Execute(Evaluate(stmt.Condition) ? stmt.IfBranch : stmt.ElseBranch);
    }

    public bool VisitLiteral(Literal expr)
    {
        return expr.Value;
    }

    public bool VisitVariable(Variable expr)
    {
        try { return _gameState!.Environment[expr.Name]; }
        catch (KeyNotFoundException) { return false; }
    }
}