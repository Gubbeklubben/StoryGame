using System.Text;
using api.Models;
using api.StaticAnalysis;

namespace api.Services;

public class StoryValidator(IChoiceCfgBuilder choiceCfgBuilder) :
    IStoryValidator, Statement.IVisitor<string>, Expression.IVisitor<string>
{
    private readonly List<Error> _errors = [];
    private readonly DirectedGraph<StoryAct> _storyGraph = new();
    private readonly HashSet<int> _targetedStoryActs = [];

    public Result Validate(Choice choice)
    {
        ValidateChoice(choice, tryAddEdges: false);
        return new Result(_errors);
    }

    public Result Validate(Story story)
    {
        if (story.RootStoryActId == null)
            _errors.Add(MissingRootStoryAct());
        
        foreach (var storyAct in story.StoryActs)
            _storyGraph.AddNode(storyAct.StoryActId, storyAct);

        foreach (var choice in story.StoryActs.SelectMany(act => act.Choices))
            ValidateChoice(choice, tryAddEdges: true);

        foreach (var storyAct in story.StoryActs)
        {
            if (storyAct.StoryActId != story.RootStoryActId
                    && !_targetedStoryActs.Contains(storyAct.StoryActId))
                _errors.Add(UnusedStoryAct(
                    storyAct.StoryActId,
                    storyAct.Title));
        }
        var unreachable = story.RootStoryActId == null
            ? story.StoryActs
            : _storyGraph.UnreachableNodes(story.RootStoryActId.Value);

        foreach (var storyAct in unreachable)
        {
            if (!_targetedStoryActs.Contains(storyAct.StoryActId))
                continue;
            
            _errors.Add(UnreachableStoryAct(
                storyAct.StoryActId,
                storyAct.Title));
        }
        
        return new Result(_errors);
    }

    private void ValidateChoice(Choice choice, bool tryAddEdges)
    {
        var cfg = choiceCfgBuilder.BuildChoiceCfg(choice.Statements, choice.Text);

        if (cfg.NodeCount == 0)
        {
            _errors.Add(MissingGotoStoryActStatement(
                choice.StoryActId,
                choice.ChoiceId,
                choice.Text,
                []));
            return;
        }

        foreach (var path in cfg.SimplePaths(0))
            ResolvePath(path, choice, tryAddEdges);

        foreach (var basicBlock in cfg.UnreachableNodes(0).
                     Where(basicBlock => basicBlock.Statements.Any()))
        {
            _errors.Add(UnreachableStatements(
                choice.StoryActId,
                choice.ChoiceId,
                basicBlock));
        }
    }

    private void ResolvePath(
        IReadOnlyList<BasicBlock> path,
        Choice choice,
        bool tryAddEdge)
    {
        foreach (var item in path.SelectMany(block => block.Enumerate()))
        {
            if (item.stmt is not Statement.GotoStoryAct gotoStmt)
                continue;
            
            if (gotoStmt.StoryActId == choice.StoryActId)
            {
                _errors.Add(InvalidGotoStoryActStatement(
                    "Self pointing goto statement",
                    choice.StoryActId,
                    choice.ChoiceId,
                    item.idx));
                return;
            }
            if (!tryAddEdge)
                return;
            
            try
            {
                _storyGraph.AddEdge(choice.StoryActId, gotoStmt.StoryActId);
                _targetedStoryActs.Add(gotoStmt.StoryActId);
            }
            catch (ArgumentException)
            {
                _errors.Add(InvalidGotoStoryActStatement(
                    $"No such story act: {choice.StoryActId}",
                    choice.StoryActId,
                    choice.ChoiceId,
                    item.idx));
            }
            return;
        }
        _errors.Add(MissingGotoStoryActStatement(
            choice.StoryActId,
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
    
    public string VisitAssignVariable(Statement.AssignVariable stmt)
    {
        return $"{stmt.Name} = {stmt.Value.Accept(this)};";
    }

    public string VisitGotoStoryAct(Statement.GotoStoryAct stmt)
    {
        return $"goto story act {stmt.StoryActId};";
    }

    public string VisitIfElse(Statement.IfElse stmt)
    {
        return $"If ({stmt.Condition.Accept(this)}) ->";
    }

    public string VisitLiteral(Expression.Literal expr)
    {
        return expr.Value.ToString();
    }

    public string VisitVariable(Expression.Variable expr)
    {
        return expr.Name;
    }

    private static Error MissingRootStoryAct()
    {
        return new Error(
            ErrorType.MissingRootStoryAct,
            "Story has no root act");
    }

    private static Error UnusedStoryAct(int storyActId, string title)
    {
        return new Error(
            ErrorType.UnusedStoryAct,
            $"Story act '{title}' is never used",
            StoryActId: storyActId);
    }

    private static Error UnreachableStoryAct(int storyActId, string title)
    {
        return new Error(
            ErrorType.UnreachableStoryAct,
            $"Story act '{title}' is unreachable",
            StoryActId: storyActId);
    }

    private Error MissingGotoStoryActStatement(
        int storyActId,
        int choiceId,
        string choiceText,
        IReadOnlyList<BasicBlock> path)
    {
        return new Error(
            ErrorType.MissingGotoStoryActStatement,
            $"Missing goto statement in choice '{choiceText}', path: {Stringify(path)}",
            StoryActId: storyActId,
            ChoiceId: choiceId,
            Path: path.SelectMany(block => block.Indices()));
    }

    private static Error InvalidGotoStoryActStatement(
        string message,
        int storyActId,
        int choiceId,
        int stmtIndex)
    {
        return new Error(
            ErrorType.InvalidGotoStoryActStatement,
            message,
            StoryActId: storyActId,
            ChoiceId: choiceId,
            StmtIndex: stmtIndex);
    }

    private static Error UnreachableStatements(
        int storyActId,
        int choiceId,
        BasicBlock block)
    {
        return new Error(
            ErrorType.UnreachableStatements,
            $"Unreachable statements",
            StoryActId: storyActId,
            ChoiceId: choiceId,
            Path: block.Indices());
    }
}