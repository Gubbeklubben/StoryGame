using StoryGameMVC.Models;
using StoryGameMVC.Models.Validation;

namespace StoryGameMVC.Services;

public class CfgBuilder : ICfgBuilder<IReadOnlyList<object>>,
    Statement.IVoidVisitor,
    Expression.IVoidVisitor
{
    private readonly IList<IList<object>> _nodes = [[]];
    private readonly IList<IList<int>> _edges = [[]];
    
    public DirectedGraph<IReadOnlyList<object>> BuildForStory(StoryAct rootStoryAct)
    {
        throw new NotImplementedException();
    }
    
    public DirectedGraph<IReadOnlyList<object>> BuildForChoice(IEnumerable<Statement> statements)
    {
        ProcessStatements(statements);

        if (!_nodes[0].Any())
            return new DirectedGraph<IReadOnlyList<object>>([], []);
        
        var blocks = _nodes
            .Select(b => b.AsReadOnly())
            .ToList();
        var edges = _edges
            .Select(e => e.AsReadOnly())
            .ToList();
        
        return new DirectedGraph<IReadOnlyList<object>>(blocks, edges);
    }

    private void AddToCurrentNode(object obj)
    {
        // ^1 equivalent to [-1] in python
        _nodes[^1].Add(obj);
    }

    private void AddNode(bool edgeFromPrevious)
    {
        _nodes.Add([]);
        _edges.Add([]);
        
        if (edgeFromPrevious)
            AddEdge(_nodes.Count - 2, _nodes.Count - 1);
    }

    private void AddEdge(int from, int to)
    {
        _edges[from].Add(to);
    }
    
    private void ProcessStatements(IEnumerable<Statement> statements)
    {
        foreach (var stmt in statements)
            ProcessStatement(stmt);
    }

    private void ProcessStatement(Statement stmt)
    {
        stmt.Accept(this);
    }

    private void ProcessExpression(Expression expr)
    {
        expr.Accept(this);
    }

    public void VisitAssignVariable(Statement.AssignVariable stmt)
    {
        AddToCurrentNode(stmt);
    }

    public void VisitGotoStoryAct(Statement.GotoStoryAct stmt)
    {
        AddNode(edgeFromPrevious: true);
        AddToCurrentNode(stmt);
        // Anything fm here on is unreachable
        AddNode(edgeFromPrevious: false);
    }

    public void VisitIfElse(Statement.IfElse stmt)
    {
        if (_nodes[0].Any())
            AddNode(edgeFromPrevious: true);
        
        ProcessExpression(stmt.Condition);
        var conditionIdx = _nodes.Count - 1;
        
        AddNode(edgeFromPrevious: false);
        AddEdge(conditionIdx, _nodes.Count - 1);
        ProcessStatements(stmt.IfBranch);
        var ifBranchIdx = _nodes.Count - 1;
        
        AddNode(edgeFromPrevious: false);
        AddEdge(conditionIdx, _nodes.Count - 1);
        ProcessStatements(stmt.ElseBranch);
        
        AddNode(edgeFromPrevious: true);
        AddEdge(ifBranchIdx, _nodes.Count - 1);
    }

    public void VisitLiteral(Expression.Literal expr)
    {
        AddToCurrentNode(expr);
    }

    public void VisitVariable(Expression.Variable expr)
    {
        AddToCurrentNode(expr);
    }
}