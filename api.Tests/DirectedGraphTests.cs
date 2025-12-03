using api.StaticAnalysis;

namespace api.Tests;

public class DirectedGraphTests
{
    private static DirectedGraph<T> BuildGraph<T>(
        IList<T> nodes,
        IList<IList<int>> edges)
    {
        if (nodes.Count != edges.Count)
            throw new ArgumentException("Number of nodes and edges must be the same.");
        
        var graph = new DirectedGraph<T>();

        for (var id = 0; id < nodes.Count; id++)
            graph.AddNode(id, nodes[id]);

        for (var source = 0; source < edges.Count; source++)
        {
            foreach (var dest in edges[source])
                graph.AddEdge(source,  dest);
        }
        return graph;
    }

    // Used to convert ImmutableArray to IEnumerable to avoid ref. comparison
    private static void AssertPathsEqual<T>(
        IEnumerable<T> expected,
        IEnumerable<T> actual)
    {
        Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void TestEmpty()
    {
        var graph = new DirectedGraph<int>();
        Assert.Equal(0, graph.NodeCount);
        Assert.Throws<ArgumentException>(() => graph.SimplePaths(0));
        Assert.Throws<ArgumentException>(() => graph.ReachableNodes(0));
        Assert.Throws<ArgumentException>(() => graph.UnreachableNodes(0));
    }
    
    [Fact]
    public void TestAddInvalidNode()
    {
        var graph = new DirectedGraph<string>();
        graph.AddNode(1, "Node");
        Assert.Throws<ArgumentException>(() => graph.AddNode(1, "Other Node"));
    }
    
    [Fact]
    public void TestAddInvalidEdges()
    {
        var graph = new DirectedGraph<string>();
        graph.AddNode(1, "Node");
        Assert.Throws<ArgumentException>(() => graph.AddEdge(2, 1));
        Assert.Throws<ArgumentException>(() => graph.AddEdge(1, 2));
    }
    
    [Fact]
    public void TestSimplePathsSingleNode()
    {
        var graph =  BuildGraph([1], [[]]);
        var paths = graph.SimplePaths(0);
        
        Assert.Single(paths);
        AssertPathsEqual([1], paths[0]);
    }

    [Fact]
    public void TestSimplePathsLinkedList()
    {
        var graph = BuildGraph([0, 1, 2], [[1], [2], []]);
        var paths = graph.SimplePaths(0);
        
        Assert.Single(paths);
        AssertPathsEqual([0, 1, 2], paths[0]);
    }
    
    [Fact]
    public void TestSimplePathsBinaryTree()
    {
        var graph = BuildGraph(
            [0, 1, 2, 3, 4, 5, 6],
            [[1, 2], [3, 4], [5, 6], [], [], [], []]);
        
        var paths = graph.SimplePaths(0);
        
        Assert.Equal(4, paths.Count);
        AssertPathsEqual([0, 1, 3], paths[0]);
        AssertPathsEqual([0, 1, 4], paths[1]);
        AssertPathsEqual([0, 2, 5], paths[2]);
        AssertPathsEqual([0, 2, 6], paths[3]);
    }

    [Fact]
    public void TestSimplePathsCycle()
    {
        var graph = BuildGraph([0, 1, 2], [[1], [2], [0]]);
        var paths = graph.SimplePaths(0);
        Assert.Empty(paths);
    }
    
    [Fact]
    public void TestSimplePathsStar()
    {
        var graph = BuildGraph(
            [0, 1, 2, 3, 4, 5],
            [[1, 2, 3, 4, 5], [], [], [], [], []]);
        var paths = graph.SimplePaths(0);
        
        Assert.Equal(5, paths.Count);
        AssertPathsEqual([0, 1], paths[0]);
        AssertPathsEqual([0, 2], paths[1]);
        AssertPathsEqual([0, 3], paths[2]);
        AssertPathsEqual([0, 4], paths[3]);
        AssertPathsEqual([0, 5], paths[4]);
    }

    [Fact]
    public void TestSimplePathsIfElse()
    {
        var graph = BuildGraph(
            [0, 1, 2, 3],
            [[1, 2], [3], [3], []]);
        var paths = graph.SimplePaths(0);
        
        Assert.Equal(2, paths.Count);
        AssertPathsEqual([0, 1, 3], paths[0]);
        AssertPathsEqual([0, 2, 3], paths[1]);
    }

    [Fact]
    public void TestSimplePathsDisconnected()
    {
        var graph = BuildGraph(
            [0, 1, 2, 3],
            [[1], [], [3], []]);
        var paths = graph.SimplePaths(0);
        
        Assert.Single(paths);
        AssertPathsEqual([0, 1], paths[0]);
    }

    [Fact]
    public void TestSimplePathsSelfLoop()
    {
        var graph = BuildGraph(
            [0, 1, 2],
            [[0, 1], [2], []]);
        var paths = graph.SimplePaths(0);
        
        Assert.Single(paths);
        AssertPathsEqual([0, 1, 2], paths[0]);
    }

    [Fact]
    public void TestSimplePathsParallelEdges()
    {
        var graph = BuildGraph(
            [0, 1], [[1, 1], []]);
        var paths = graph.SimplePaths(0);
        
        Assert.Equal(2, paths.Count);
        AssertPathsEqual([0, 1], paths[0]);
        AssertPathsEqual([0, 1], paths[1]);
    }
    
    [Fact]
    public void TestSimplePathsComplex()
    {
        List<string> nodes = ["A", "B", "C", "D", "E", "F", "G", "H", "I"];
        List<IList<int>> edges =
        [
            [1, 3],
            [2, 4],
            [5, 6],
            [8],
            [3],
            [],
            [4],
            [],
            [6]
        ];
        var graph = BuildGraph(nodes, edges);
        var paths = graph.SimplePaths(0);
        Assert.Single(paths);
        AssertPathsEqual(["A", "B", "C", "F"], paths[0]);
    }

    [Fact]
    public void TestSimplePathsSpecificDestination()
    {
        List<string> nodes = ["A", "B", "C", "D"];
        List<IList<int>> edges = [
            [1, 2],
            [3],
            [1, 3],
            [],
        ];
        var graph = BuildGraph(nodes, edges);
        var paths = graph.SimplePaths(0, 1);
        
        Assert.Equal(2, paths.Count);
        AssertPathsEqual(["A", "B"], paths[0]);
        AssertPathsEqual(["A", "C", "B"], paths[1]);
    }
    
    [Fact]
    public void TestReachableNodesSingle()
    {
        const string node = "Node";
        var graph = BuildGraph([node], [[]]);
        var reachable = graph.ReachableNodes(0);
        Assert.Contains(node, reachable);
    }
    
    [Fact]
    public void TestReachableLinkedListConnected()
    {
        var graph = BuildGraph([0, 1, 2], [[1], [2], []]);
        var reachable0 = graph.ReachableNodes(0).ToHashSet();
        var reachable1 = graph.ReachableNodes(1).ToHashSet();
        var reachable2 = graph.ReachableNodes(2).ToHashSet();
        
        Assert.Contains(0, reachable0);
        Assert.Contains(1, reachable0);
        Assert.Contains(2, reachable0);
        Assert.DoesNotContain(0, reachable1);
        Assert.Contains(1, reachable1);
        Assert.Contains(2, reachable1);
        Assert.DoesNotContain(0, reachable2);
        Assert.DoesNotContain(1, reachable2);
        Assert.Contains(2, reachable2);
    }

    [Fact]
    public void TestReachableNodesTwoDisconnected()
    {
        const string node1 = "Node1";
        const string node2 = "Node2";
        var graph = BuildGraph([node1, node2], [[], []]);
        var reachable1 = graph.ReachableNodes(0);
        var reachable2 = graph.ReachableNodes(1);

        Assert.DoesNotContain(node2, reachable1);
        Assert.DoesNotContain(node1, reachable2);
    }
}