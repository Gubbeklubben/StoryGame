using System.Text;
using api.Models;
using api.StaticAnalysis;

namespace api.Services;

public class StoryAnalyser(IChoiceCfgBuilder choiceCfgBuilder) :
    IStoryAnalyser, Statement.IVisitor<string>, Expression.IVisitor<string>
{
    private readonly List<Error> _errors = [];
    private readonly DirectedGraph<Act> _storyGraph = new();
    private readonly HashSet<int> _targetedActs = [];

    public IReadOnlyList<Error> Analyse(Story story)
    {
        if (story.RootActId == null)
            _errors.Add(MissingRootAct());
        
        foreach (var act in story.Acts)
            _storyGraph.AddNode(act.ActId, act);

        foreach (var choice in story.Acts.SelectMany(act => act.Choices))
            ValidateChoice(choice);

        foreach (var act in story.Acts)
        {
            if (act.ActId != story.RootActId
                    && !_targetedActs.Contains(act.ActId))
                _errors.Add(UnusedAct(
                    act.ActId,
                    act.Title));
        }
        IEnumerable<Act> unreachable = story.RootActId == null
            ? story.Acts
            : _storyGraph.UnreachableNodes(story.RootActId.Value);

        foreach (var act in unreachable)
        {
            if (!_targetedActs.Contains(act.ActId))
                continue;
            
            _errors.Add(UnreachableAct(
                act.ActId,
                act.Title));
        }

        return _errors.AsReadOnly();
    }

    private void ValidateChoice(Choice choice)
    {
        var cfg = choiceCfgBuilder.BuildChoiceCfg(choice.Statements, choice.Text);

        if (cfg.NodeCount == 0)
        {
            _errors.Add(MissingGotoActStatement(
                choice.ActId,
                choice.ChoiceId,
                choice.Text,
                []));
            return;
        }

        foreach (var path in cfg.SimplePaths(0))
            ResolvePath(path, choice);

        foreach (var basicBlock in cfg.UnreachableNodes(0).
                     Where(basicBlock => basicBlock.Statements.Any()))
        {
            _errors.Add(UnreachableStatements(
                choice.ActId,
                choice.ChoiceId,
                basicBlock));
        }
    }

    private void ResolvePath(IReadOnlyList<BasicBlock> path, Choice choice)
    {
        foreach (var item in path.SelectMany(block => block.Enumerate()))
        {
            if (item.stmt is not GotoAct gotoStmt)
                continue;
            
            if (gotoStmt.ActId == choice.ActId)
            {
                _errors.Add(InvalidGotoActStatement(
                    "Self pointing goto statement",
                    choice.ActId,
                    choice.ChoiceId,
                    item.idx));
                return;
            }
            try
            {
                _storyGraph.AddEdge(choice.ActId, gotoStmt.ActId);
                _targetedActs.Add(gotoStmt.ActId);
            }
            catch (ArgumentException)
            {
                _errors.Add(InvalidGotoActStatement(
                    $"No such story act: {choice.ActId}",
                    choice.ActId,
                    choice.ChoiceId,
                    item.idx));
            }
            return;
        }
        _errors.Add(MissingGotoActStatement(
            choice.ActId,
            choice.ChoiceId,
            choice.Text,
            path));
    }

    private string Stringify(IEnumerable<BasicBlock> path)
    {
        var builder = new StringBuilder("[");
        
        foreach (var basicBlock in path)
        {
            builder.Append("[ ").Append($"<{basicBlock.Label}>").Append(' ');
            foreach (var stmt in basicBlock.Statements)
            {
                builder.Append(stmt.Accept(this)).Append(' ');
            }
            builder.Append("] ");
        }
        return builder.Remove(builder.Length - 1, 1).Append(']').ToString();
    }
    
    public string VisitAssignVariable(AssignVariable stmt)
    {
        return $"{stmt.Name} = {stmt.Value.Accept(this)};";
    }

    public string VisitGotoAct(GotoAct stmt)
    {
        return $"goto act {stmt.ActId};";
    }

    public string VisitIfElse(IfElse stmt)
    {
        return $"If ({stmt.Condition.Accept(this)}) ->";
    }

    public string VisitLiteral(Literal expr)
    {
        return expr.Value.ToString();
    }

    public string VisitVariable(Variable expr)
    {
        return expr.Name;
    }

    private static Error MissingRootAct()
    {
        return new Error(
            ErrorType.MissingRootAct,
            "Story has no root act");
    }

    private static Error UnusedAct(int actId, string title)
    {
        return new Error(
            ErrorType.UnusedAct,
            $"Story act '{title}' is never used",
            ActId: actId);
    }

    private static Error UnreachableAct(int actId, string title)
    {
        return new Error(
            ErrorType.UnreachableAct,
            $"Story act '{title}' is unreachable",
            ActId: actId);
    }

    private Error MissingGotoActStatement(
        int actId,
        int choiceId,
        string choiceText,
        IReadOnlyList<BasicBlock> path)
    {
        return new Error(
            ErrorType.MissingGotoActStatement,
            $"Missing goto statement in choice '{choiceText}', path: {Stringify(path)}",
            ActId: actId,
            ChoiceId: choiceId,
            Path: path.SelectMany(block => block.Indices()));
    }

    private static Error InvalidGotoActStatement(
        string message,
        int actId,
        int choiceId,
        int stmtIndex)
    {
        return new Error(
            ErrorType.InvalidGotoActStatement,
            message,
            ActId: actId,
            ChoiceId: choiceId,
            StmtIndex: stmtIndex);
    }

    private static Error UnreachableStatements(
        int actId,
        int choiceId,
        BasicBlock block)
    {
        return new Error(
            ErrorType.UnreachableStatements,
            $"Unreachable statements",
            ActId: actId,
            ChoiceId: choiceId,
            Path: block.Indices());
    }
}