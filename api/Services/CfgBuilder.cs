using StoryGameMVC.Models;
using StoryGameMVC.Models.Validation;

namespace StoryGameMVC.Services;

public class CfgBuilder : ICfgBuilder<IReadOnlyList<object>>,
    Statement.IVoidVisitor
{
    private readonly IList<IList<object>> _nodes = [[]];
    private readonly IList<IList<int>> _edges = [[]];
    
    private void AddToCurrentNode(object obj)
    {
        // ^1 equivalent to [-1] in python
        _nodes[^1].Add(obj);
    }

    private void AddNode()
    {
        _nodes.Add([]);
        _edges.Add([]);
    }

    private void AddEdge(int from, int to)
    {
        _edges[from].Add(to);
    }

    public DirectedGraph<IReadOnlyList<object>> BuildForStory(StoryAct rootStoryAct)
    {
        throw new NotImplementedException();
    }
    
    public DirectedGraph<IReadOnlyList<object>> BuildForStatements(IEnumerable<Statement> statements)
    {
        ProcessStatements(statements);

        if (!_nodes[0].Any())
            return new DirectedGraph<IReadOnlyList<object>>([], []);
        
        var blocks = _nodes
            .Select(n => n.AsReadOnly())
            .ToList();
        var edges = _edges
            .Select(e => e.AsReadOnly())
            .ToList();
        
        return new DirectedGraph<IReadOnlyList<object>>(blocks, edges);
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
        AddToCurrentNode(expr);
    }

    public void VisitAssignVariable(Statement.AssignVariable stmt)
    {
        AddToCurrentNode(stmt);
    }

    public void VisitGotoStoryAct(Statement.GotoStoryAct stmt)
    {
        AddToCurrentNode(stmt);
        AddNode();
        AddToCurrentNode("Unreachable");
    }

    public void VisitIfElse(Statement.IfElse stmt)
    {
        ProcessExpression(stmt.Condition);
        var conditionIdx = _nodes.Count - 1;
        
        AddNode();
        AddEdge(conditionIdx, _nodes.Count - 1);
        ProcessStatements(stmt.IfBranch);
        var ifBranchIdx = _nodes.Count - 1;
        
        AddNode();
        AddEdge(conditionIdx, _nodes.Count - 1);
        ProcessStatements(stmt.ElseBranch);
        var elseBranchIdx = _nodes.Count - 1;

        AddNode();
        AddToCurrentNode("EndIf");
        AddEdge(ifBranchIdx, _nodes.Count - 1);
        AddEdge(elseBranchIdx, _nodes.Count - 1);
    }
}