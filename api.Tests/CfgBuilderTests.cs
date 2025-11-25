using api.Models;
using api.Services;

namespace api.Tests;

public class CfgBuilderTests
{
    [Fact]
    public void TestBuildForEmptyStmt()
    {
        var graph = new CfgBuilder().BuildCfg([]);
        
        Assert.Equal(1, graph.NodeCount);
        Assert.Empty(graph.GetNode(0));
    }
    
    [Fact]
    public void TestBuildForSingleNonBranchingStmt()
    {
        var stmt = new AssignVariable("testVar", true);
        var graph = new CfgBuilder().BuildCfg([stmt]);
        
        Assert.Equal(1, graph.NodeCount);
        Assert.Equal([stmt],  graph.GetNode(0));
        Assert.Empty(graph.GetEdges(0));
    }
    
    [Fact]
    public void TestBuildForMultipleNonBranchingStmts()
    {
        var statements =
            new List<Statement>
            {
                new AssignVariable("testVar", true),
                new AssignVariable("testVar2", true),
                new AssignVariable("testVar3", true)
            };
        var graph = new CfgBuilder().BuildCfg(statements);
        
        Assert.Equal(1, graph.NodeCount);
        Assert.Equal(statements, graph.GetNode(0));
    }
    
    [Fact]
    public void TestBuildForGoto()
    {
        var statements =
            new List<Statement>
            {
                new AssignVariable("testVar", true),
                new GotoAct(0),
                new AssignVariable("testVar2", true),
            };
        var graph = new CfgBuilder().BuildCfg(statements);
        
        Assert.Equal(2, graph.NodeCount);
        Assert.Equal([statements[0], statements[1]], graph.GetNode(0));
        Assert.Equal(statements[2], graph.GetNode(1)[^1]);
        
        Assert.Empty(graph.GetEdges(0));
        Assert.Empty(graph.GetEdges(1));
    }
    
    [Fact]
    public void TestBuildForIfElse()
    {
        var condition = new Variable("condition"); 
        
        var ifBranch = new List<Statement>
            { new AssignVariable("ifBranchVar", true) };
        
        var elseBranch = new List<Statement>
            { new AssignVariable("elseBranchVar", true) };
        
        var statements = new List<Statement>
            { new IfElse(condition, ifBranch, elseBranch) };
        
        var graph = new CfgBuilder().BuildCfg(statements);
        
        Assert.Equal(4, graph.NodeCount);
        Assert.Equal(statements, graph.GetNode(0));
        Assert.Equal(ifBranch, graph.GetNode(1));
        Assert.Equal(elseBranch, graph.GetNode(2));
        
        Assert.Equal([1, 2], graph.GetEdges(0));
        Assert.Equal([3], graph.GetEdges(1));
        Assert.Equal([3], graph.GetEdges(2));
    }
    
    [Fact]
    public void TestBuildForIfElseWithSubsequentStmt()
    {
        var condition = new Variable("condition"); 
        
        var ifBranch = new List<Statement>
            { new AssignVariable("ifBranchVar", true) };
        
        var elseBranch = new List<Statement>
            { new AssignVariable("elseBranchVar", true) };
        
        var finalStmt = new AssignVariable("finalVar", true);
        var statements = new List<Statement>
        {
            new IfElse(condition, ifBranch, elseBranch),
            finalStmt
        };
        var graph = new CfgBuilder().BuildCfg(statements);
        
        Assert.Equal(4, graph.NodeCount);
        Assert.Equal(finalStmt, graph.GetNode(3)[^1]);
    }
    
    [Fact]
    public void TestBuildForNestedIfElse()
    {
        var condition1 = new Variable("condition1");
        var condition2 = new Variable("condition2");
        
        var nestedIfBranch = new List<Statement>
        {
            new AssignVariable("nestedIfVar", true)
        };

        var nestedElseBranch = new List<Statement>
        {
            new AssignVariable("nestedElseVar", false)
        };
        
        var ifBranch = new List<Statement>
        {
            new IfElse(condition2, nestedIfBranch, nestedElseBranch),
        };

        var elseBranch = new List<Statement>
        {
            new AssignVariable("elseVar", true)
        };
        
        var statements = new List<Statement>
        {
            new AssignVariable("startVar", true),
            new IfElse(condition1, ifBranch, elseBranch),
            new AssignVariable("endVar", false)
        };
        
        var graph = new CfgBuilder().BuildCfg(statements);
        
        Assert.Equal(7, graph.NodeCount);
        Assert.Equal(statements[1], graph.GetNode(0)[^1]);
        Assert.Equal(ifBranch[0], graph.GetNode(1)[^1]);
        Assert.Equal([1, 5], graph.GetEdges(0));
        Assert.Equal([4], graph.GetEdges(2));
        Assert.Equal([4], graph.GetEdges(3));
        Assert.Equal([6], graph.GetEdges(4));
        Assert.Equal([6], graph.GetEdges(5));
    }
    
    [Fact]
    public void TestBuildForDoublyNestedIfElse()
    {
        var condition1 = new Variable("condition1");
        var condition2 = new Variable("condition2");
        var condition3 = new Variable("condition3");

        var innermostIf = new IfElse(
            condition3,
            [new AssignVariable("innermostIfVar", true)],
            [new AssignVariable("innermostElseVar", true)]
        );

        var midIf = new IfElse(
            condition2,
            [new AssignVariable("midIfVar", true)],
            [innermostIf]
        );

        var outerIf = new IfElse(
            condition1,
            [midIf],
            [new AssignVariable("outerElseVar", true)]
        );
        
        var graph = new CfgBuilder().BuildCfg([outerIf]);
        
        Assert.Equal(10, graph.NodeCount);
        Assert.Equal([1, 8], graph.GetEdges(0));
        Assert.Equal([2, 3], graph.GetEdges(1));
        Assert.Equal([7], graph.GetEdges(2));
        Assert.Equal([4, 5],  graph.GetEdges(3));
        Assert.Equal([6], graph.GetEdges(4));
        Assert.Equal([6], graph.GetEdges(5));
        Assert.Equal([7], graph.GetEdges(6));
        Assert.Equal([9], graph.GetEdges(7));
        Assert.Equal([9], graph.GetEdges(8));
        Assert.Empty(graph.GetEdges(9));
    }
    
    [Fact]
    public void TestIfGotoElseEmptySubsequentGoto()
    {
        var condition = new Variable("condition");
        var conditionalGoto = new GotoAct(0);
        var subsequentGoto = new GotoAct(1);
        var statements = new List<Statement>
        {
            new IfElse(
                condition,
                [conditionalGoto],
                []
            ),
            subsequentGoto
        };
        var graph = new CfgBuilder().BuildCfg(statements);
        
        Assert.Equal(6, graph.NodeCount);
        Assert.Equal([1, 3], graph.GetEdges(0));
        Assert.Empty(graph.GetEdges(1));
        Assert.Equal([4],  graph.GetEdges(2));
        Assert.Equal([4],  graph.GetEdges(3));
        Assert.Empty(graph.GetEdges(4));
    }

    [Fact]
    public void TestBuilderDoesReset()
    {
        var cfgBuilder = new CfgBuilder();
        cfgBuilder.BuildCfg([new AssignVariable("x", true)]);
        // If the next does not throw ArgumentException, all should be well
        cfgBuilder.BuildCfg([new AssignVariable("y", true)]);
    }
}