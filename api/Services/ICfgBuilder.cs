using api.Models;
using api.StaticAnalysis;

namespace api.Services;

public interface ICfgBuilder
{
    DirectedGraph<IReadOnlyList<Statement>> BuildCfg(IEnumerable<Statement> statements);
}