using api.Models;
using api.StaticAnalysis;

namespace api.Services;

public interface IControlFlowGraphBuilder<T>
{
    DirectedGraph<T> BuildControlFlowGraph(IEnumerable<Statement> statements);
}