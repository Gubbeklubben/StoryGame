using api.Models;
using api.Services;
using api.StaticAnalysis;

namespace api.Tests;

public class ChoiceCfgBuilderTests
{
    [Fact]
    public void TestBuildForEmptyStmt()
    {
        var graph = new ChoiceCfgBuilder().BuildChoiceCfg(
            [], nameof(TestBuildForEmptyStmt));
        
        Assert.Empty(graph.Nodes);
        // graph constructor would throw if not edges also empty
    }
    
    [Fact]
    public void TestBuildForSingleNonBranchingStmt()
    {
        var stmt = new AssignVariable("testVar", true);
        var graph = new ChoiceCfgBuilder().BuildChoiceCfg(
            [stmt], nameof(TestBuildForSingleNonBranchingStmt));
        
        Assert.Single(graph.Nodes);
        Assert.Equal([stmt],  graph.Nodes[0].Statements);
        Assert.Empty(graph.Edges[0]);
        AssertStatementIndices([stmt], graph.Nodes.Values);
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
        var graph = new ChoiceCfgBuilder().BuildChoiceCfg(
            statements, nameof(TestBuildForMultipleNonBranchingStmts));
        
        Assert.Single(graph.Nodes);
        Assert.Equal(statements, graph.Nodes[0].Statements);
        AssertStatementIndices(statements, graph.Nodes.Values);
    }
    
    [Fact]
    public void TestBuildForGoto()
    {
        var statements =
            new List<Statement>
            {
                new AssignVariable("testVar", true),
                new GotoStoryAct(0),
                new AssignVariable("testVar2", true),
            };
        var graph = new ChoiceCfgBuilder().BuildChoiceCfg(
            statements, nameof(TestBuildForGoto));
        
        Assert.Equal(2, graph.Nodes.Count);
        Assert.Equal([statements[0], statements[1]], graph.Nodes[0].Statements);
        Assert.Equal(statements[2], graph.Nodes[1].Statements[^1]);
        
        Assert.Empty(graph.Edges[0]);
        Assert.Empty(graph.Edges[1]);
        AssertStatementIndices(statements, graph.Nodes.Values);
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
        
        var graph = new ChoiceCfgBuilder().BuildChoiceCfg(
            statements, nameof(TestBuildForIfElse));
        
        Assert.Equal(4, graph.Nodes.Count);
        Assert.Equal(statements, graph.Nodes[0].Statements);
        Assert.Equal(ifBranch, graph.Nodes[1].Statements);
        Assert.Equal(elseBranch, graph.Nodes[2].Statements);
        
        Assert.Equal([1, 2], graph.Edges[0]);
        Assert.Equal([3], graph.Edges[1]);
        Assert.Equal([3], graph.Edges[2]);
        AssertStatementIndices(statements, graph.Nodes.Values);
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
        
        var graph = new ChoiceCfgBuilder().BuildChoiceCfg(
            statements,
            nameof(TestBuildForIfElseWithSubsequentStmt));
        
        Assert.Equal(4, graph.Nodes.Count);
        Assert.Equal(finalStmt, graph.Nodes[3].Statements[^1]);
        AssertStatementIndices(statements, graph.Nodes.Values);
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
        
        var graph = new ChoiceCfgBuilder().BuildChoiceCfg(
            statements, nameof(TestBuildForNestedIfElse));
        
        Assert.Equal(7, graph.Nodes.Count);
        Assert.Equal(statements[1], graph.Nodes[0].Statements[^1]);
        Assert.Equal(ifBranch[0], graph.Nodes[1].Statements[^1]);
        Assert.Equal([1, 5], graph.Edges[0]);
        Assert.Equal([4], graph.Edges[2]);
        Assert.Equal([4], graph.Edges[3]);
        Assert.Equal([6], graph.Edges[4]);
        Assert.Equal([6], graph.Edges[5]);
        AssertStatementIndices(statements, graph.Nodes.Values);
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
        var graph = new ChoiceCfgBuilder().BuildChoiceCfg(
            [outerIf], nameof(TestBuildForDoublyNestedIfElse));
        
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
        AssertStatementIndices([outerIf], graph.Nodes.Values);
    }


    [Fact]
    public void TestIfGotoElseEmptySubsequentGoto()
    {
        var condition = new Variable("condition");
        var conditionalGoto = new GotoStoryAct(0);
        var subsequentGoto = new GotoStoryAct(1);
        var statements = new List<Statement>
        {
            new IfElse(
                condition,
                [conditionalGoto],
                []
            ),
            subsequentGoto
        };
        var graph = new ChoiceCfgBuilder().BuildChoiceCfg(
            statements, nameof(TestIfGotoElseEmptySubsequentGoto));
        
        Assert.Equal(6, graph.Nodes.Count);
        Assert.Equal([1, 3], graph.Edges[0]);
        Assert.Empty(graph.Edges[1]);
        Assert.Equal([4],  graph.Edges[2]);
        Assert.Equal([4],  graph.Edges[3]);
        Assert.Empty(graph.Edges[4]);
        AssertStatementIndices(statements, graph.Nodes.Values);
    }
    
    
    
    /* Flatten an AST and assert that indices produced by the cfg builder
     * can be used to correctly identify statements the intended way.
     */ 
    private static void AssertStatementIndices(
        IEnumerable<Statement> original,
        IEnumerable<BasicBlock> blocks)
    {
        var flattened = new AstFlattener().Flatten(original);
        var result = new List<Statement>(flattened.Count);
        
        foreach (var block in blocks)
        {
            foreach (var item in block.Enumerate())
                result.Insert(item.idx, item.stmt);
        }
        Assert.Equal(flattened, result);
    }
    
    private class AstFlattener : Statement.IVoidVisitor
    {
        private readonly List<Statement> _result = [];

        internal IReadOnlyList<Statement> Flatten(IEnumerable<Statement> statements)
        {
            Process(statements);
            return _result.AsReadOnly();
        }

        private void Process(IEnumerable<Statement> statements)
        {
            foreach (var statement in statements)
            {
                statement.Accept(this);
            }
        }

        public void VisitAssignVariable(AssignVariable stmt)
        {
            _result.Add(stmt);
        }

        public void VisitGotoStoryAct(GotoStoryAct stmt)
        {
            _result.Add(stmt);
        }

        public void VisitIfElse(IfElse stmt)
        {
            _result.Add(stmt);
            Process(stmt.IfBranch);
            Process(stmt.ElseBranch);
        }
    }

    [Fact]
    public void TestBuilderDoesReset()
    {
        var cfgBuilder = new ChoiceCfgBuilder();
        cfgBuilder.BuildChoiceCfg([new AssignVariable("x", true)], "X");
        // If the next does not throw ArgumentException, all should be well
        cfgBuilder.BuildChoiceCfg([new AssignVariable("y", true)], "Y");
    }
}