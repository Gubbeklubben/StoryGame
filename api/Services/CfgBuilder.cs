using api.Models;
using api.StaticAnalysis;

namespace api.Services;

/*  Creates a control flow graph for a sequence of statements.
 *  Goto act statements exits the current scope.
 *
 *  The control flow graph is represented by a directed graph rooted at
 *  nodeId 0 where node values are the statement sequences representing
 *  basic blocks in the control flow.
 *
 *  This is done to create a data structure that makes it straight
 *  forward both to compute all execution paths, and find all unreachable
 *  statements, for a given choice.
 */
public class CfgBuilder : ICfgBuilder, Statement.IVoidVisitor
{
    private List<Statement> _currBlock = [];
    private DirectedGraph<IReadOnlyList<Statement>>? _graph;
    
    public DirectedGraph<IReadOnlyList<Statement>> BuildCfg(IEnumerable<Statement> statements)
    {
        _graph = new DirectedGraph<IReadOnlyList<Statement>>();
        _graph.AddNode(0, _currBlock);
        ProcessStatements(statements);
        return _graph;
    }
    
    private void ProcessStatements(IEnumerable<Statement> statements)
    {
        foreach (var stmt in statements)
        {
            stmt.Accept(this);
        }
    }

    public void VisitAssignVariable(AssignVariable stmt)
    {
        _currBlock.Add(stmt);
    }

    public void VisitGotoAct(GotoAct stmt)
    {
        _currBlock.Add(stmt);
        AddNode();  // Any stmt added to this node is unreachable
    }

    public void VisitIfElse(IfElse stmt)
    {
        _currBlock.Add(stmt);
        var predecessorId = _graph!.NodeCount - 1;
        
        AddNode();
        AddEdge(from: predecessorId);
        ProcessStatements(stmt.IfBranch);
        var ifBranchId = _graph.NodeCount - 1;
        
        AddNode();
        AddEdge(from: predecessorId);
        ProcessStatements(stmt.ElseBranch);
        var elseBranchId = _graph.NodeCount - 1;

        AddNode();
        AddEdge(from: ifBranchId);
        AddEdge(from: elseBranchId);
    }

    private void AddNode()
    {
        _currBlock = [];
        _graph!.AddNode(_graph.NodeCount, _currBlock);
    }

    private void AddEdge(int from)
    {
        _graph!.AddEdge(from, _graph.NodeCount - 1);
    }
}