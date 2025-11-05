/*using api.Models;
using api.Models.SemanticValidation;

namespace api.Services;

public class SemanticValidator :
    ISemanticValidator,
    Statement.IVoidVisitor,
    Expression.IVoidVisitor
{
    [Flags]  // Powers of two must be explicitly assigned
    private enum VariableStates {
        Assigned = 1,
        Read = 2
    }

    // A convenient way to propagate discovery of goto's to parent blocks
    private class Block(Block? parentBlock, bool isExpectingGoto)
    {
        internal Block? ParentBlock { get; } = parentBlock;
        internal bool IsExpectingGoto { get; private set;  } = isExpectingGoto;

        internal void FoundGotoStatement()
        {
            IsExpectingGoto = false;
            ParentBlock?.FoundGotoStatement();
        }
    }

    private readonly HashSet<int> _visitedStoryActIds = [];
    private readonly Dictionary<string, VariableStates> _variableStates = [];
    private readonly List<ValidationError> _errors = [];

    private int? _rootStoryActId;
    private int? _currStoryActId;
    private string _currChoice = "";
    private Block? _currBlock;

    public readonly List<string> Debug = [];

    public ValidationReport Validate(Choice choice)
    {
        throw new NotImplementedException();
    }

    public ValidationReport Validate(Story story)
    {
        _rootStoryActId = story.RootStoryActId;
        
        foreach (var storyAct in  story.StoryActs)
        {
            _currStoryActId = storyAct.StoryActId;
            Validate(storyAct);
            _currStoryActId = null;
        }
        DetectIsolatedActs(story.StoryActs);
        CheckVariableStates();
        
        return new ValidationReport(story.StoryId, null, null, _errors);
    }

    private void Validate(StoryAct storyAct)
    {
        foreach (var choice in storyAct.Choices)
        {
            _currChoice = choice.Text;
            Validate(choice.Statements, expectGoto: true);
            _currChoice = "";
        }
    }

    private void Validate(IEnumerable<Statement> statements, bool expectGoto)
    {
        _currBlock = new Block(_currBlock, expectGoto);
        
        foreach (var stmt in statements)
            Validate(stmt);
        
        if (expectGoto && _currBlock.IsExpectingGoto)
            _errors.Add(new ValidationError(
                ErrorCode.MissingGotoStatement,
                $"Missing GotoStoryAct in choice {_currChoice}",
                _currStoryActId)
            );
        _currBlock = _currBlock.ParentBlock;
    }

    private void Validate(Statement stmt)
    {
        stmt.Accept(this);
    }

    private void Validate(Expression expr)
    {
        expr.Accept(this);
    }

    private void DetectIsolatedActs(IEnumerable<StoryAct> allActs)
    {
        foreach (var storyAct in allActs)
        {
            // Root does not need to be revisited
            if (IsRoot(storyAct.StoryActId))
                continue;
            
            if (!_visitedStoryActIds.Contains(storyAct.StoryActId))
                _errors.Add(new ValidationError(
                    ErrorCode.IsolatedStoryAct,
                    $"StoryAct with title {storyAct.Title} is not part of the story",
                    storyAct.StoryActId)
                );
        }
    }

    private bool IsRoot(int storyActId)
    {
        return _rootStoryActId == storyActId;
    }

    private void CheckVariableStates()
    {
        foreach (var entry in _variableStates
                     .Where(entry => entry.Value != (VariableStates.Assigned | VariableStates.Read)))
        {
            if (entry.Value.HasFlag(VariableStates.Read))
            {
                _errors.Add(new ValidationError(
                    ErrorCode.VariableReadNotAssigned,
                    $"Variable {entry.Key} is used but never assigned",
                    null)
                );
            }

            if (entry.Value.HasFlag(VariableStates.Assigned))
            {
                _errors.Add(new ValidationError(
                    ErrorCode.VariableAssignedNotRead,
                    $"Variable {entry.Key} is assigned but never used",
                    null)
                );
            }
        }
    }

    public void VisitAssignVariable(Statement.AssignVariable stmt)
    {
        Validate(stmt.Value);
        
        if (_variableStates.TryGetValue(stmt.Name, out var varState))
        {
            _variableStates[stmt.Name] = varState | VariableStates.Assigned;
            return;
        }
        _variableStates[stmt.Name] = VariableStates.Assigned;
    }

    public void VisitGotoStoryAct(Statement.GotoStoryAct stmt)
    {
        // TODO: Validate that stmt.StoryActId as actually in the current story
        
        Debug.Add($"    Enter visit act, state: {_currBlock}");
        // Avoid introducing multiple errors
        _visitedStoryActIds.Add(stmt.StoryActId);
        
        if (_currBlock!.IsExpectingGoto)
        {
            _currBlock.FoundGotoStatement();
            return;
        }
        _errors.Add(new ValidationError(
            ErrorCode.ConflictingGotoStatements,
            $"Conflicting GotoStoryAct's in choice {_currChoice}",
            _currStoryActId)
        );
    }

    public void VisitIfElse(Statement.IfElse stmt)
    {
        // Currently expecting goto -> expected in both branches
        var expectGoto = _currBlock!.IsExpectingGoto;
        
        Validate(stmt.Condition);
        Validate(stmt.IfBranch, expectGoto: expectGoto);
        Validate(stmt.ElseBranch, expectGoto: expectGoto);
    }

    public void VisitLiteral(Expression.Literal expr)
    {
        // Do nothing.
    }

    public void VisitVariable(Expression.Variable expr)
    {
        if (_variableStates.TryGetValue(expr.Name, out var varState))
        {
            _variableStates[expr.Name] = varState | VariableStates.Read;
            return;
        }
        _variableStates[expr.Name] = VariableStates.Read;
    }
}*/