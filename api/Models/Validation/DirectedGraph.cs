using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StoryGameMVC.Models.Validation;


public class DirectedGraph<T>
{
    public readonly IReadOnlyList<T> Nodes;
    public readonly IReadOnlyList<IReadOnlyList<int>> Edges;

    public DirectedGraph(
        IReadOnlyList<T> nodes,
        IReadOnlyList<IReadOnlyList<int>> edges) 
    {
        if (nodes.Count != edges.Count)
            throw new ArgumentException("nodes and edges lists must have same size");
        
        Nodes = nodes;
        Edges = edges;
    }

    private class DfsStackFrame(int currNode, int nextEdge = 0)
    {
        public readonly int CurrNode = currNode;
        public int nextEdge { get; set; } = nextEdge;
    }

    /* Find all simple paths from the first node to any leaf/sink.
     * Use iterative dfs because it is fun, and to eliminate any risk
     * of overflowing the call stack.
     */
    public IReadOnlyList<IReadOnlyList<T>> SimplePaths()
    {
        if (Nodes.Count == 0)
            return new List<IReadOnlyList<T>>();
        
        var stack = new Stack<DfsStackFrame>([new DfsStackFrame(0)]);
        var visited = new HashSet<int>();
        var currPath = new List<T>();
        var paths = new List<IReadOnlyList<T>>();
        
        while (stack.Count > 0)
        {
            var frame = stack.Peek();

            if (frame.nextEdge == 0)
            {
                if (!visited.Add(frame.CurrNode))
                {
                    stack.Pop();
                    continue;
                }
                currPath.Add(Nodes[frame.CurrNode]);
            }

            if (frame.nextEdge < Edges[frame.CurrNode].Count)
            {
                stack.Push(new DfsStackFrame(Edges[frame.CurrNode][frame.nextEdge]));
                frame.nextEdge++;
            }
            else
            {
                if (Edges[frame.CurrNode].Count == 0)
                    paths.Add(new List<T>(currPath).AsReadOnly());
                
                stack.Pop();
                currPath.RemoveAt(currPath.Count - 1);
                visited.Remove(frame.CurrNode);
            }
        }
        return paths.AsReadOnly();
    }
}