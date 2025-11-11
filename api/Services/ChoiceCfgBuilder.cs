using api.Models;
using api.StaticAnalysis;

namespace api.Services;

public class ChoiceCfgBuilder :
    IChoiceCfgBuilder,
    Statement.IVoidVisitor, Expression.IVisitor<string>
{
    private int _currStmtIndex;
    private List<Statement> _currBlock = [];
    private DirectedGraph<BasicBlock>? _graph;
    
    public DirectedGraph<BasicBlock> BuildChoiceCfg(
        ICollection<Statement> choiceStatements, 
        string choiceText)
    {
        if (choiceStatements.Count == 0)
            return new DirectedGraph<BasicBlock>();

        _graph = new DirectedGraph<BasicBlock>();
        _graph.AddNode(0, new BasicBlock(choiceText, 0, _currBlock));
        ProcessStatements(choiceStatements);
        
        return _graph;
    }
    
    private void ProcessStatements(IEnumerable<Statement> statements)
    {
        foreach (var stmt in statements)
        {
            stmt.Accept(this);
        }
    }

    public void VisitAssignVariable(Statement.AssignVariable stmt)
    {
        _currBlock.Add(stmt);
        _currStmtIndex++;
    }

    public void VisitGotoStoryAct(Statement.GotoStoryAct stmt)
    {
        _currBlock.Add(stmt);
        _currStmtIndex++;
        AddNode("Unreachable");
    }

    public void VisitIfElse(Statement.IfElse stmt)
    {
        _currBlock.Add(stmt);
        _currStmtIndex++;
        var predecessorId = _graph!.NodeCount - 1;
        
        AddNode($"If branch ({stmt.Condition.Accept(this)} -> true)");
        AddEdge(from: predecessorId);
        ProcessStatements(stmt.IfBranch);
        var ifBranchId = _graph.NodeCount - 1;
        
        AddNode($"Else branch ({stmt.Condition.Accept(this)} -> false)");
        AddEdge(from: predecessorId);
        ProcessStatements(stmt.ElseBranch);
        var elseBranchId = _graph.NodeCount - 1;

        AddNode($"Endif ({stmt.Condition.Accept(this)})");
        AddEdge(from: ifBranchId);
        AddEdge(from: elseBranchId);
    }
    
    public string VisitLiteral(Expression.Literal expr)
    {
        return expr.Value.ToString();
    }

    public string VisitVariable(Expression.Variable expr)
    {
        return expr.Name;
    }

    private void AddNode(string label)
    {
        _currBlock = [];
        _graph!.AddNode(_graph.NodeCount, new BasicBlock(label, _currStmtIndex, _currBlock));
    }

    private void AddEdge(int from)
    {
        _graph!.AddEdge(from, _graph.NodeCount - 1);
    }
}