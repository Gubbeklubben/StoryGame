using System.Collections.Immutable;

namespace api.StaticAnalysis;

public class DirectedGraph<T>
{
    private readonly Dictionary<int, T> _nodes = [];
    private readonly Dictionary<int, List<int>> _edges = [];
    
    public int NodeCount => _nodes.Count;

    public void AddNode(int id, T value)
    {
        if (!_nodes.TryAdd(id, value))
            throw new ArgumentException($"Node with id {id} already exists");
        
        _edges.Add(id, []);
    }

    public void AddEdge(int fromId, int toId)
    {
        if (!_nodes.ContainsKey(fromId))
            throw NodeDoesNotExist(fromId);

        if (!_nodes.ContainsKey(toId))
            throw NodeDoesNotExist(toId);
        
        _edges[fromId].Add(toId);
    }

    public T GetNode(int nodeId)
    {
        return _nodes.TryGetValue(nodeId, out var node)
            ? node
            : throw NodeDoesNotExist(nodeId);
    }

    public IReadOnlyList<int> GetEdges(int fromId)
    {
        return _edges.TryGetValue(fromId, out var edges)
            ? edges
            : throw NodeDoesNotExist(fromId);
    }

    public IReadOnlyList<ImmutableArray<T>> SimplePaths(int fromId, int? toId = null)
    {
        if (!_nodes.ContainsKey(fromId))
            throw NodeDoesNotExist(fromId);
        
        if (toId != null && !_nodes.ContainsKey(toId.Value))
            throw NodeDoesNotExist(toId.Value);

        List<ImmutableArray<T>> paths = [];
        List<T> currPath = [];

        ExplicitStackDfs(fromId, OnNodeEntry, OnNodeExit);

        return paths.AsReadOnly();
        
        // Local functions
        bool IsDestination(int nodeId)
        {
            if (toId != null)
                return nodeId == toId.Value;
            
            return _edges[nodeId].Count == 0;
        }
        bool OnNodeEntry(int nodeId)
        {
            currPath.Add(_nodes[nodeId]);
            
            if (!IsDestination(nodeId))
                return false;

            paths.Add([..currPath]);
            return true;
        }
        void OnNodeExit(int nodeId, ISet<int> visited)
        {
            currPath.RemoveAt(currPath.Count - 1);
            visited.Remove(nodeId);
        }
    }

    public IReadOnlySet<T> ReachableNodes(int fromId)
    {
        if (!_nodes.ContainsKey(fromId))
            throw NodeDoesNotExist(fromId);
        
        HashSet<T> result = [];

        ExplicitStackDfs(fromId,
            onNodeEntry: nodeId =>
            {
                result.Add(_nodes[nodeId]);
                return false;
            },
            onNodeExit: (_, _) => {});

        return result;
    }

    public IReadOnlySet<T> UnreachableNodes(int fromId)
    {
        var reachable = ReachableNodes(fromId);
        return _nodes.Values.Where(node => !reachable.Contains(node)).ToHashSet();
    }
    
    private class DfsStackFrame(int currNode, int nextEdge = 0)
    {
        public readonly int CurrNode = currNode;
        public int NextEdge { get; set; } = nextEdge;
    }

    /* Use an explicit stack (as taught in DAVE3606 spring 2025) mainly for
     * fun. (Well done to the user creating a story large enough to overflow
     * the call stack if we had used recursion. Now we can handle that crazy
     * scenario too).
     */
    private void ExplicitStackDfs(
        int fromId,
        Func<int, bool> onNodeEntry,
        Action<int, ISet<int>> onNodeExit)
    {
        var stack = new Stack<DfsStackFrame>([new DfsStackFrame(fromId)]);
        var visited = new HashSet<int>();

        while (stack.Count > 0)
        {
            var frame = stack.Peek();

            if (frame.NextEdge == 0)  // Start of recursive call
            {
                // Do not want to go on forever
                if (!visited.Add(frame.CurrNode))
                {
                    stack.Pop();
                    continue;
                }
                // Internal contract: onNodeEntry -> true -> early exit
                if (onNodeEntry(frame.CurrNode))
                {
                    onNodeExit(frame.CurrNode, visited);
                    stack.Pop();
                    continue;
                }
            }
            if (frame.NextEdge < _edges[frame.CurrNode].Count)  // Neighbours
            {
                stack.Push(new DfsStackFrame(_edges[frame.CurrNode][frame.NextEdge]));
                frame.NextEdge++;
            }
            else
            {
                onNodeExit(frame.CurrNode, visited);
                stack.Pop();
            }
        }
    }
    
    private static ArgumentException NodeDoesNotExist(int nodeId)
    {
        return new ArgumentException($"Node with id {nodeId} does not exist");
    }
}