using Microsoft.AspNetCore.Mvc.ViewFeatures;
using StoryGameMVC.Models;

namespace StoryGameMVC.Services;

public class StoryValidator :
    IStoryValidator,
    Statement.IVoidVisitor,
    Expression.IVoidVisitor
{
    [Flags]  // Powers of two must be explicitly assigned
    private enum VariableStates {
        Assigned = 1,
        Read = 2
    }
    
    private readonly HashSet<int> _visitedStoryActIds = [];
    private readonly Dictionary<string, VariableStates> _variableStates = [];
    private readonly List<StoryValidationError> _errors = [];
    
    private int? _currentStoryActId;
    private string _currentChoice = "";
    private bool _isExpectingGoto;
    
    public StoryValidationReport Validate(Story story)
    {
        
        foreach (var storyAct in  story.StoryActs)
        {
            _currentStoryActId = storyAct.StoryActId;
            Validate(storyAct);
            _currentStoryActId = null;
        }
        // Any act that has at least one goto will now be in the set
        DetectIsolatedActs(story.StoryActs);
        // All variables should be both assigned and read
        CheckVariableStates();
        
        return new StoryValidationReport(story.StoryId, _errors.Count == 0, _errors);
    }

    private void Validate(StoryAct storyAct)
    {
        foreach (var choice in storyAct.Choices)
        {
            _currentChoice = choice.Text;
            Validate(choice.Statements);
            _currentChoice = "";
        }
    }

    private void Validate(IEnumerable<Statement> statements)
    {
        // Every sequence of statements in a choice must contain one GotoStoryAct
        _isExpectingGoto = true;
        
        foreach (var stmt in statements)
            Validate(stmt);
        
        if (!_isExpectingGoto)
            return;
        
        // Missing GotoStoryAct statement
        _errors.Add(new StoryValidationError(
            _currentStoryActId,
            $"Missing GotoStoryAct in choice {_currentChoice}"));
        
        _isExpectingGoto = false;  // reset
    }

    private void Validate(Statement stmt)
    {
        stmt.Accept(this);
    }

    private void DetectIsolatedActs(IEnumerable<StoryAct> allActs)
    {
        foreach (var storyAct in allActs)
        {
            if (!_visitedStoryActIds.Contains(storyAct.StoryActId))
                _errors.Add(new StoryValidationError(
                    storyAct.StoryActId,
                    $"StoryAct with title {storyAct.Title} is not part of the story."));;
        }
    }

    private void CheckVariableStates()
    {
        foreach (var entry in _variableStates)
        {
            if (entry.Value == (VariableStates.Assigned | VariableStates.Read))
                continue;

            var errorMsg = "";
            
            if (entry.Value.HasFlag(VariableStates.Read))
                errorMsg = $"Variable {entry.Key} is used but never assigned.";
            
            if (entry.Value.HasFlag(VariableStates.Assigned))
                errorMsg = $"Variable {entry.Key} is assigned but never used.";
            
            _errors.Add(new StoryValidationError(null, errorMsg));
        }
    }

    public void VisitAssignVariable(Statement.AssignVariable stmt)
    {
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
        
        if (_isExpectingGoto)
        {
            _visitedStoryActIds.Add(stmt.StoryActId);
            _isExpectingGoto = false;
            return;
        }
        _errors.Add(new StoryValidationError(
            _currentStoryActId,
            $"Conflicting GotoStoryAct's in choice {_currentChoice}"));
    }

    public void VisitIfElse(Statement.IfElse stmt)
    {
        Validate(stmt.IfBranch);
        Validate(stmt.ElseBranch);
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
}