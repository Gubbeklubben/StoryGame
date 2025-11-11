using api.Models;
using api.StaticAnalysis;

namespace api.Services;

public interface IChoiceCfgBuilder
{
    /* Build and return the control flow graph for a choice.
     * Index statements based on visitation order in preorder AST traversal,
     * starting at 0 (root/entry).
     */
    DirectedGraph<BasicBlock> BuildChoiceCfg(
        ICollection<Statement> choiceStatements,
        string choiceText);
}