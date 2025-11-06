using System.Text;
using api.Models;
using api.Services;
using Xunit.Abstractions;

namespace api.Tests;

public class ControlFlowGraphBuilderTests(ITestOutputHelper output)
{
    private void OutputNodes(
        string header,
        IEnumerable<IEnumerable<object>> nodes)
    {
        output.WriteLine(header);
        foreach (var node in nodes)
        {
            var line = new StringBuilder("    [");
            foreach (var obj in node)
            {
                switch (obj)
                {
                    case Statement.AssignVariable variable:
                        line.Append($" {obj.ToString()} {variable.Name}");
                        break;
                    default:
                        line.Append($" {obj}");
                        break;
                }
            }
            line.Append(" ]");
            output.WriteLine(line.ToString());
        }
        output.WriteLine("");
    }

    [Fact]
    public void TestBuildForEmptyStmt()
    {
        var graph = new ControlFlowGraphBuilder().BuildControlFlowGraph([]);
        Assert.Empty(graph.Nodes);
        // graph constructor would throw if not edges also empty
    }


    [Fact]
    public void TestBuildForSingleNonBranchingStmt()
    {
        var stmt = new Statement.AssignVariable("testVar", true);
        var graph = new ControlFlowGraphBuilder().BuildControlFlowGraph([stmt]);
        
        Assert.Single(graph.Nodes);
        Assert.Equal([stmt],  graph.Nodes[0]);
        Assert.Empty(graph.Edges[0]);
    }


    [Fact]
    public void TestBuildForMultipleNonBranchingStmts()
    {
        var statements =
            new List<Statement>
            {
                new Statement.AssignVariable("testVar", true),
                new Statement.AssignVariable("testVar2", true),
                new Statement.AssignVariable("testVar3", true)
            };
        var graph = new ControlFlowGraphBuilder().BuildControlFlowGraph(statements);
        
        Assert.Single(graph.Nodes);
        Assert.Equal(statements, graph.Nodes[0]);
    }


    [Fact]
    public void TestBuildForGoto()
    {
        var statements =
            new List<Statement>
            {
                new Statement.AssignVariable("testVar", true),
                new Statement.GotoStoryAct(0),
                new Statement.AssignVariable("testVar2", true),
            };
        var graph = new ControlFlowGraphBuilder().BuildControlFlowGraph(statements);
        OutputNodes("Goto", graph.Nodes.Values);
        
        Assert.Equal(2, graph.Nodes.Count);
        Assert.Equal([statements[0], statements[1]], graph.Nodes[0]);
        Assert.Equal(statements[2], graph.Nodes[1][^1]);
        
        Assert.Empty(graph.Edges[0]);
        Assert.Empty(graph.Edges[1]);
    }


    [Fact]
    public void TestBuildForIfElse()
    {
        var condition = new Expression.Literal(true); 
        
        var ifBranch = new List<Statement>
            { new Statement.AssignVariable("ifBranchVar", true) };
        
        var elseBranch = new List<Statement>
            { new Statement.AssignVariable("elseBranchVar", true) };
        
        var statements = new List<Statement>
            { new Statement.IfElse(condition, ifBranch, elseBranch) };
        
        var graph = new ControlFlowGraphBuilder().BuildControlFlowGraph(statements);
        OutputNodes("IfElse", graph.Nodes.Values);
        
        Assert.Equal(4, graph.Nodes.Count);
        Assert.Equal([condition], graph.Nodes[0]);
        Assert.Equal(ifBranch, graph.Nodes[1]);
        Assert.Equal(elseBranch, graph.Nodes[2]);
        
        Assert.Equal([1, 2], graph.Edges[0]);
        Assert.Equal([3], graph.Edges[1]);
        Assert.Equal([3], graph.Edges[2]);
    }
    
    [Fact]
    public void TestBuildForIfElseWithSubsequentStmt()
    {
        var condition = new Expression.Literal(true); 
        
        var ifBranch = new List<Statement>
            { new Statement.AssignVariable("ifBranchVar", true) };
        
        var elseBranch = new List<Statement>
            { new Statement.AssignVariable("elseBranchVar", true) };
        
        var finalStmt = new Statement.AssignVariable("finalVar", true);
        var statements = new List<Statement>
        {
            new Statement.IfElse(condition, ifBranch, elseBranch),
            finalStmt
        };
        
        var graph = new ControlFlowGraphBuilder().BuildControlFlowGraph(statements);
        OutputNodes("IfElse+", graph.Nodes.Values);
        
        Assert.Equal(4, graph.Nodes.Count);
        Assert.Equal(finalStmt, graph.Nodes[3][^1]);
    }
    
    [Fact]
    public void TestBuildForNestedIfElse()
    {
        var condition1 = new Expression.Literal(true);
        var condition2 = new Expression.Literal(false);
        
        var nestedIfBranch = new List<Statement>
        {
            new Statement.AssignVariable("nestedIfVar", true)
        };

        var nestedElseBranch = new List<Statement>
        {
            new Statement.AssignVariable("nestedElseVar", false)
        };
        
        var ifBranch = new List<Statement>
        {
            new Statement.IfElse(condition2, nestedIfBranch, nestedElseBranch),
        };

        var elseBranch = new List<Statement>
        {
            new Statement.AssignVariable("elseVar", true)
        };
        
        var statements = new List<Statement>
        {
            new Statement.AssignVariable("startVar", true),
            new Statement.IfElse(condition1, ifBranch, elseBranch),
            new Statement.AssignVariable("endVar", false)
        };
        
        var graph = new ControlFlowGraphBuilder().BuildControlFlowGraph(statements);
        OutputNodes("NestedIfElse", graph.Nodes.Values);
        
        Assert.Equal(7, graph.Nodes.Count);
        Assert.Equal(condition1, graph.Nodes[0][^1]);
        Assert.Equal(condition2, graph.Nodes[1][^1]);
        Assert.Equal([1, 5], graph.Edges[0]);
        Assert.Equal([4], graph.Edges[2]);
        Assert.Equal([4], graph.Edges[3]);
        Assert.Equal([6], graph.Edges[4]);
        Assert.Equal([6], graph.Edges[5]);
    }
    
    [Fact]
    public void TestBuildForDoublyNestedIfElse()
    {
        var condition1 = new Expression.Literal(true);
        var condition2 = new Expression.Literal(true);
        var condition3 = new Expression.Literal(true);

        var innermostIf = new Statement.IfElse(
            condition3,
            [new Statement.AssignVariable("innermostIfVar", true)],
            [new Statement.AssignVariable("innermostElseVar", true)]
        );

        var midIf = new Statement.IfElse(
            condition2,
            [new Statement.AssignVariable("midIfVar", true)],
            [innermostIf]
        );

        var outerIf = new Statement.IfElse(
            condition1,
            [midIf],
            [new Statement.AssignVariable("outerElseVar", true)]
        );
        var graph = new ControlFlowGraphBuilder().BuildControlFlowGraph([outerIf]);
        OutputNodes("DoublyNested", graph.Nodes.Values);
        
        Assert.Equal(10, graph.Nodes.Count);
        Assert.Equal([1, 8], graph.Edges[0]);
        Assert.Equal([2, 3], graph.Edges[1]);
        Assert.Equal([7], graph.Edges[2]);
        Assert.Equal([4, 5],  graph.Edges[3]);
        Assert.Equal([6], graph.Edges[4]);
        Assert.Equal([6], graph.Edges[5]);
        Assert.Equal([7], graph.Edges[6]);
        Assert.Equal([9], graph.Edges[7]);
        Assert.Equal([9], graph.Edges[8]);
        Assert.Empty(graph.Edges[9]);
    }


    [Fact]
    public void TestIfGotoElseEmptySubsequentGoto()
    {
        var condition = new Expression.Literal(true);
        var conditionalGoto = new Statement.GotoStoryAct(0);
        var subsequentGoto = new Statement.GotoStoryAct(0);
        var statements = new List<Statement>
        {
            new Statement.IfElse(
                condition,
                [conditionalGoto],
                []
            ),
            subsequentGoto
        };
        var graph = new ControlFlowGraphBuilder().BuildControlFlowGraph(statements);
        OutputNodes("IfGotoElseEmptyGoto", graph.Nodes.Values);
        
        Assert.Equal(6, graph.Nodes.Count);
        Assert.Equal([1, 3], graph.Edges[0]);
        Assert.Empty(graph.Edges[1]);
        Assert.Equal([4],  graph.Edges[2]);
        Assert.Equal([4],  graph.Edges[3]);
        Assert.Empty(graph.Edges[4]);
    }
}