using StoryGameMVC.Models.Validation;

namespace StoryGameMVC.Tests;

public class DirectedGraphTests
{
    [Fact]
    public void TestThrowsOnInvalidConstructorParams()
    {
        Assert.Throws<ArgumentException>(() => new DirectedGraph<int>([1, 2], []));
    }
    
    [Fact]
    public void TestSimplePathsEmpty()
    {
        var graph = new DirectedGraph<int>([], []);
        var paths = graph.SimplePaths();
        Assert.Empty(paths);
    }
    
    [Fact]
    public void TestSimplePathsSingleNode()
    {
        var graph =  new DirectedGraph<int>([1], [[]]);
        var paths = graph.SimplePaths();
        Assert.Single(paths);
        Assert.Equal([1], paths[0]);
    }

    [Fact]
    public void TestSimplePathsLinkedList()
    {
        var graph = new DirectedGraph<int>([0, 1, 2], [[1], [2], []]);
        var paths = graph.SimplePaths();
        Assert.Single(paths);
        Assert.Equal([0, 1, 2], paths[0]);
    }
    
    [Fact]
    public void TestSimplePathsBinaryTree()
    {
        var graph = new DirectedGraph<int>(
            [0, 1, 2, 3, 4, 5, 6],
            [[1, 2], [3, 4], [5, 6], [], [], [], []]);
        
        var paths = graph.SimplePaths();
        Assert.Equal(4, paths.Count);
        Assert.Equal([0, 1, 3], paths[0]);
        Assert.Equal([0, 1, 4], paths[1]);
        Assert.Equal([0, 2, 5], paths[2]);
        Assert.Equal([0, 2, 6], paths[3]);
    }

    [Fact]
    public void TestSimplePathsCycle()
    {
        var graph = new DirectedGraph<int>([0, 1, 2], [[1], [2], [0]]);
        var paths = graph.SimplePaths();
        Assert.Empty(paths);
    }
    
    [Fact]
    public void TestSimplePathsStar()
    {
        var graph = new DirectedGraph<int>(
            [0, 1, 2, 3, 4, 5],
            [[1, 2, 3, 4, 5], [], [], [], [], []]);
        var paths = graph.SimplePaths();
        Assert.Equal(5, paths.Count);
        Assert.Equal([0, 1], paths[0]);
        Assert.Equal([0, 2], paths[1]);
        Assert.Equal([0, 3], paths[2]);
        Assert.Equal([0, 4], paths[3]);
        Assert.Equal([0, 5], paths[4]);
    }

    [Fact]
    public void TestSimplePathsIfElse()
    {
        var graph = new DirectedGraph<int>(
            [0, 1, 2, 3],
            [[1, 2], [3], [3], []]);
        var paths = graph.SimplePaths();
        Assert.Equal(2, paths.Count);
        Assert.Equal([0, 1, 3], paths[0]);
        Assert.Equal([0, 2, 3], paths[1]);
    }


    [Fact]
    public void TestSimplePathsDisconnected()
    {
        var graph = new DirectedGraph<int>(
            [0, 1, 2, 3],
            [[1], [], [3], []]);
        var paths = graph.SimplePaths();
        Assert.Single(paths);
        Assert.Equal([0, 1], paths[0]);
    }


    [Fact]
    public void TestSimplePathsSelfLoop()
    {
        var graph = new DirectedGraph<int>(
            [0, 1, 2],
            [[0, 1], [2], []]);
        var paths = graph.SimplePaths();
        Assert.Single(paths);
        Assert.Equal([0, 1, 2], paths[0]);
    }


    [Fact]
    public void TestSimplePathsParallelEdges()
    {
        var graph = new DirectedGraph<int>(
            [0, 1], [[1, 1], []]);
        var paths = graph.SimplePaths();
        Assert.Equal(2, paths.Count);
        Assert.Equal([0, 1], paths[0]);
        Assert.Equal([0, 1], paths[1]);
    }


    [Fact]
    public void TestSimplePathsComplex()
    {
        List<string> nodes = ["A", "B", "C", "D", "E", "F", "G", "H", "I"];
        List<List<int>> edges =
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
        var graph = new DirectedGraph<string>(nodes, edges);
        var paths = graph.SimplePaths();
        Assert.Single(paths);
        Assert.Equal(["A", "B", "C", "F"], paths[0]);
    }
}