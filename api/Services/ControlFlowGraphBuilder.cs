using api.Models;
using api.StaticAnalysis;

namespace api.Services;

public class ControlFlowGraphBuilder :
    IControlFlowGraphBuilder<IReadOnlyList<object>>,
    Statement.IVoidVisitor
{
    private readonly DirectedGraph<IReadOnlyList<object>>  _graph = new();
    private List<object> _currNode = [];

    public ControlFlowGraphBuilder()
    {
        _graph.AddNode(_graph.NodeCount, _currNode);
    }
    
    public DirectedGraph<IReadOnlyList<object>> BuildControlFlowGraph(IEnumerable<Statement> statements)
    {
        ProcessStatements(statements);
        
        // Empty enumerable -> empty graph
        if (_graph.NodeCount == 1 && !_graph.Nodes[0].Any())
            return new DirectedGraph<IReadOnlyList<object>>();
        
        return _graph;
    }
    
    private void ProcessStatements(IEnumerable<Statement> statements)
    {
        foreach (var stmt in statements)
            stmt.Accept(this);
    }

    public void VisitAssignVariable(Statement.AssignVariable stmt)
    {
        _currNode.Add(stmt);
    }

    public void VisitGotoStoryAct(Statement.GotoStoryAct stmt)
    {
        _currNode.Add(stmt);
        AddNode();
        _currNode.Add("Unreachable");
    }

    public void VisitIfElse(Statement.IfElse stmt)
    {
        _currNode.Add(stmt.Condition);  // Nothing more to do with expr's per now
        var conditionIdx = _graph.NodeCount - 1;
        
        AddNode();
        AddEdge(from: conditionIdx);
        ProcessStatements(stmt.IfBranch);
        var ifBranchIdx = _graph.NodeCount - 1;
        
        AddNode();
        AddEdge(from: conditionIdx);
        ProcessStatements(stmt.ElseBranch);
        var elseBranchIdx = _graph.NodeCount - 1;

        AddNode();
        _currNode.Add("Endif");
        AddEdge(from: ifBranchIdx);
        AddEdge(from: elseBranchIdx);
    }

    private void AddNode()
    {
        _currNode = [];
        _graph.AddNode(_graph.NodeCount, _currNode);
    }

    private void AddEdge(int from)
    {
        _graph.AddEdge(from, _graph.NodeCount - 1);
    }
}