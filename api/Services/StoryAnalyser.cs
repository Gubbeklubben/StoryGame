using System.Text;
using api.Models;
using api.StaticAnalysis;

namespace api.Services;

public class StoryAnalyser(ICfgBuilder cfgBuilder) :
    IStoryAnalyser, Statement.IVisitor<string>, Expression.IVisitor<string>
{
    private readonly List<Problem> _problems = [];
    private readonly DirectedGraph<Act> _storyGraph = new();
    private readonly HashSet<int> _targetedActs = [];

    public IReadOnlyList<Problem> Analyse(Story story)
    {
        if (story.RootActId == 0)
            _problems.Add(MissingRootAct());
        
        foreach (var act in story.Acts)
            _storyGraph.AddNode(act.ActId, act);

        // Edges are added to the story graph when resolving choice paths
        foreach (var choice in story.Acts.SelectMany(act => act.Choices))
            AnalyseChoice(choice);

        foreach (var act in story.Acts)
        {
            if (act.ActId == story.RootActId)
                continue;
            
            if (!_targetedActs.Contains(act.ActId))
                _problems.Add(UnusedAct(act));
        }
        
        IEnumerable<Act> unreachable = story.RootActId == 0
            ? story.Acts
            : _storyGraph.UnreachableNodes(story.RootActId);

        foreach (var act in unreachable)
        {
            if (_targetedActs.Contains(act.ActId))  // unused takes precedence
                _problems.Add(UnreachableAct(act));
        }
        return _problems.AsReadOnly();
    }

    private void AnalyseChoice(Choice choice)
    {
        var cfg = cfgBuilder.BuildCfg(choice.Statements);
        List<Statement> unreachable = [];
        
        foreach (var path in cfg.SimplePaths(0))
            ResolvePath(choice, path);
        
        foreach (var statements in cfg.UnreachableNodes(0))
            unreachable.AddRange(statements);
        
        if (unreachable.Count > 0)
            _problems.Add(UnreachableStatements(choice, unreachable));
    }

    private void ResolvePath(
        Choice choice,
        IReadOnlyList<IReadOnlyList<Statement>> path)
    {
        foreach (var stmt in path.SelectMany(statements => statements))
        {
            if (stmt is not GotoAct gotoStmt)
                continue;
            
            if (gotoStmt.ActId == choice.ActId)
            {
                _problems.Add(SelfPointingGotoAct(choice));
                return;
            }
            try
            {
                _storyGraph.AddEdge(choice.ActId, gotoStmt.ActId);
                _targetedActs.Add(gotoStmt.ActId);
            }
            catch (ArgumentException)
            {
                _problems.Add(NonExistentGotoActTarget(choice));
            }
            return;
        }
        _problems.Add(MissingGotoActStatement(choice));
    }
    
    private static Problem MissingRootAct()
    {
        return new Problem(
            ProblemType.MissingRootAct, 
            "Any story must have a root act.");
    }

    private static Problem UnusedAct(Act act)
    {
        return new Problem(
            ProblemType.UnusedAct,
            $"Act '{act.Title}' is not the target of any goto act.",
            ActId: act.ActId);
    }

    private static Problem UnreachableAct(Act act)
    {
        return new Problem(
            ProblemType.UnreachableAct,
            $"Act '{act.Title}' can never be reached.",
            ActId: act.ActId);
    }

    private Problem MissingGotoActStatement(Choice choice)
    {
        var act = _storyGraph.GetNode(choice.ActId);
        
        return new Problem(
            ProblemType.MissingGotoAct,
            ChoiceErrorDescription(
                act.Title, choice.Text,
                "Every execution path must contain a goto act"),
            ActId: choice.ActId,
            ChoiceId: choice.ChoiceId);
    }
    
    private Problem SelfPointingGotoAct(Choice choice)
    {
        var act = _storyGraph.GetNode(choice.ActId);
        
        return new Problem(
            ProblemType.InvalidGotoAct,
            ChoiceErrorDescription(
                act.Title, choice.Text,
                "Goto act can not target the containing act"),
            choice.ActId,
            choice.ChoiceId);
    }

    private Problem NonExistentGotoActTarget(Choice choice)
    {
        var act = _storyGraph.GetNode(choice.ActId);
        
        return new Problem(
            ProblemType.InvalidGotoAct,
            ChoiceErrorDescription(
                act.Title, choice.Text,
                "Target act does not exist"),
            choice.ActId,
            choice.ChoiceId);
    }

    private Problem UnreachableStatements(
        Choice choice,
        IEnumerable<Statement> statements)
    {
        var act = _storyGraph.GetNode(choice.ActId);
        
        return new Problem(
            ProblemType.UnreachableStatements,
            ChoiceErrorDescription(
                act.Title, choice.Text,
                $"The following will never be executed: " +
                $" {Stringify(statements)}"),
            ActId: choice.ActId,
            ChoiceId: choice.ChoiceId);
    }

    private static string ChoiceErrorDescription(
        string actTitle,
        string choiceText,
        string content)
    {
        return $"In act '{actTitle}', choice '{choiceText}' - {content}.";
    }

    private string Stringify(IEnumerable<Statement> statements)
    {
        var builder = new StringBuilder();

        foreach (var stmt in statements)
        {
            var substr =  stmt.Accept(this);
            
            if (substr.Length > 0) 
                builder.Append(substr).Append(", ");
        }
        builder.Remove(builder.Length - 2, 2);
        
        // Be a good boy and replace that last ','
        var idx =  builder.Length - 1;
        var c = builder[idx];

        while (idx > 0 && c != ',')
            c = builder[--idx];

        if (idx <= 0)
            return builder.ToString();
        
        builder.Remove(idx, 1);
        builder.Insert(idx, " and");

        return builder.ToString();
    }

    public string VisitAssignVariable(AssignVariable stmt)
    {
        return $"AssignVariable({stmt.Name} = {stmt.Value.Accept(this)})";
    }

    public string VisitGotoAct(GotoAct stmt)
    {
        string target;
        try
        {
            target = _storyGraph.GetNode(stmt.ActId).Title;
        }
        catch (ArgumentException)
        {
            target = $"ActId: {stmt.ActId}";
        }
        return $"GotoAct({target})";
    }

    public string VisitIfElse(IfElse stmt)
    {
        return $"If({stmt.Condition.Accept(this)})";
    }

    public string VisitLiteral(Literal expr)
    {
        return expr.Value.ToString();
    }

    public string VisitVariable(Variable expr)
    {
        return expr.Name;
    }
}