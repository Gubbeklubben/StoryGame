using System.Collections.Immutable;

namespace api.StaticAnalysis;

public class DirectedGraph<T>
{
    private readonly Dictionary<int, T> _nodes = new();
    private readonly Dictionary<int, List<int>> _edges = new();
    
    public IReadOnlyDictionary<int, T> Nodes => _nodes;
    public IReadOnlyDictionary<int, List<int>> Edges => _edges;
    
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
    
    public IReadOnlyList<ImmutableArray<T>> SimplePaths(
        int fromId,
        int? toId = null)
    {
        if (!_nodes.ContainsKey(fromId))
            throw NodeDoesNotExist(fromId);
        
        if (toId != null && !_nodes.ContainsKey(toId.Value))
            throw NodeDoesNotExist(toId.Value);

        List<ImmutableArray<T>> paths = [];
        List<T> currPath = [];
        
        ExplicitStackDfs(
            fromId: fromId,
            backtrack: true,
            onNodeEntry: nodeId =>
            {
                currPath.Add(_nodes[nodeId]);
            
                if (!IsDestination(nodeId))
                    return false;

                paths.Add([..currPath]);
                return true;
            },
            onNodeExit: () => { currPath.RemoveAt(currPath.Count - 1); });

        return paths.AsReadOnly();
        
        // Local function
        bool IsDestination(int nodeId)
        {
            if (toId != null)
                return nodeId == toId.Value;
            
            return _edges[nodeId].Count == 0;
        }
    }

    public IReadOnlySet<int> ReachableNodeIds(int fromId)
    {
        if (!_nodes.ContainsKey(fromId))
            throw NodeDoesNotExist(fromId);
        
        HashSet<int> result = [];
        
        ExplicitStackDfs(
            fromId: fromId,
            backtrack: false,
            onNodeEntry: nodeId =>
            {
                result.Add(nodeId);
                return false;
            },
            onNodeExit: () => {});
        
        return result;
    }

    public IReadOnlySet<T> ReachableNodes(int fromId)
    {
        if (!_nodes.ContainsKey(fromId))
            throw NodeDoesNotExist(fromId);
        
        HashSet<T> result = [];
        
        ExplicitStackDfs(
            fromId: fromId,
            backtrack: false,
            onNodeEntry: nodeId =>
            {
                result.Add(_nodes[nodeId]);
                return false;
            },
            onNodeExit: () => {});

        return result;
    }

    private static ArgumentException NodeDoesNotExist(int nodeId)
    {
        return new ArgumentException($"Node with id {nodeId} does not exist");
    }
    
    private class DfsStackFrame(int currNode, int nextEdge = 0)
    {
        public readonly int CurrNode = currNode;
        public int nextEdge { get; set; } = nextEdge;
    }

    private void ExplicitStackDfs(
        int fromId,
        bool backtrack,
        Func<int, bool> onNodeEntry,
        Action onNodeExit)
    {
        var stack = new Stack<DfsStackFrame>([new DfsStackFrame(fromId)]);
        var visited = new HashSet<int>();

        while (stack.Count > 0)
        {
            var frame = stack.Peek();

            if (frame.nextEdge == 0)  // Start of recursive call
            {
                if (!visited.Add(frame.CurrNode))  // true -> revisit -> return
                {
                    stack.Pop();
                    continue;
                }
                if (onNodeEntry(frame.CurrNode))
                {
                    onNodeExit();
                    if (backtrack)
                        visited.Remove(frame.CurrNode);

                    stack.Pop();
                    continue;
                }
            }
            if (frame.nextEdge < _edges[frame.CurrNode].Count)  // Neighbours
            {
                stack.Push(new DfsStackFrame(_edges[frame.CurrNode][frame.nextEdge]));
                frame.nextEdge++;
            }
            else
            {
                onNodeExit();
                if (backtrack)
                    visited.Remove(frame.CurrNode);
                
                stack.Pop();
            }
        }
    }
}