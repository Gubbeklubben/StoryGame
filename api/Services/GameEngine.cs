using api.Models;
using StoryGameMVC.Services;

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
 *
 * The use of the visitor design pattern is justified by the
 * need to implement static analysis to enforce some language semantics
 * before making a story playable. This is work in progress and not
 * included in oblig2.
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