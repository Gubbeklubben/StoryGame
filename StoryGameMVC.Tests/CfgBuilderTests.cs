using StoryGameMVC.Models;
using StoryGameMVC.Services;

namespace StoryGameMVC.Tests;

public class CfgBuilderTests
{
    [Fact]
    public void TestBuildForEmptyStmt()
    {
        var graph = new CfgBuilder().BuildForChoice([]);
        Assert.Empty(graph.Nodes);
        // graph constructor would throw if not edges also empty
    }


    [Fact]
    public void TestBuildForSingleNonBranchingStmt()
    {
        var stmt = new Statement.AssignVariable("testVar", true);
        var graph = new CfgBuilder().BuildForChoice([stmt]);
        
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
        var graph = new CfgBuilder().BuildForChoice(statements);
        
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
        var graph = new CfgBuilder().BuildForChoice(statements);
        
        Assert.Equal(3, graph.Nodes.Count);
        Assert.Equal([statements[0]], graph.Nodes[0]);
        Assert.Equal([statements[1]], graph.Nodes[1]);
        Assert.Equal([statements[2]], graph.Nodes[2]);
        
        Assert.Equal([1],  graph.Edges[0]);
        Assert.Equal([],  graph.Edges[1]);
        Assert.Equal([], graph.Edges[2]);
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
        
        var graph = new CfgBuilder().BuildForChoice(statements);
        
        Assert.Equal(4, graph.Nodes.Count);
        Assert.Equal([condition], graph.Nodes[0]);
        Assert.Equal(ifBranch, graph.Nodes[1]);
        Assert.Equal(elseBranch, graph.Nodes[2]);
        Assert.Empty(graph.Nodes[3]);
        
        Assert.Equal([1, 2], graph.Edges[0]);
        Assert.Equal([3], graph.Edges[1]);
        Assert.Equal([3], graph.Edges[2]);
        Assert.Empty(graph.Edges[3]);
    }
}