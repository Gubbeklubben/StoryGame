using api.Models;

namespace api.StaticAnalysis;

/* Used as nodes in Choice control flow graphs.
 * Represents a sequence of statements where control
 * can only enter at beginning and leave at end.
 */
public class BasicBlock(
    string label,
    int leaderIndex,
    IList<Statement> statements)
{
    public string Label => label;
    public int LeaderIndex => leaderIndex;
    public IReadOnlyList<Statement> Statements => statements.AsReadOnly();

    public IEnumerable<int> Indices()
    {
        return Statements.Select((_, idx) => idx + leaderIndex);
    }

    public IEnumerable<(int idx, Statement stmt)> Enumerate()
    {
        return Statements.Select((stmt, idx) => (idx + leaderIndex, stmt));
    }
}