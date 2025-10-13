using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace StoryGameMVC.Models;

public class Link
{
    public int LinkId { get; private set; }  // private setter for EF Core
    [Required] 
    public string Text { get; set; }
    
    // navigation prop back to parent act, private setters for EF Core
    public int SourceId { get; private set; }
    public StoryAct Source { get; private set; } = null!;
    
    public int DefaultDestinationId { get; set; }
    public StoryAct DefaultDestination { get; set; } = null!;
    public ICollection<VariableAssignment> DefaultSideEffects
        { get; private set; } = new Collection<VariableAssignment>();
    
    public Condition? Condition { get; set; }
    public int? OnFalseDestinationId { get; set; }
    public StoryAct? OnFalseDestination { get; set; }

    public ICollection<VariableAssignment> OnFalseSideEffects
        { get; private set; } = new Collection<VariableAssignment>();

    /*
     * Not entirely clear to me how Link instances will be created.
     * Here is a set of constructors in the case Link instances
     * are created in application code. EF Core should be able to
     * work with all of these too.
     */
    public Link(
        string text,
        int defaultDestinationId)
    {
        Text = text;
        DefaultDestinationId = defaultDestinationId;
    }

    public Link(
        string text,
        int defaultDestinationId,
        Condition condition,
        int onFalseDestinationId) : this(text, defaultDestinationId)
    {
        Condition = condition;
        OnFalseDestinationId = onFalseDestinationId;
    }

    public Link(
        string text,
        StoryAct defaultDestination)
    {
        Text = text;
        DefaultDestination = defaultDestination;
    }

    public Link(
        string text,
        StoryAct defaultDestination,
        Condition condition,
        StoryAct onFalseDestination) : this(text, defaultDestination)
    {
        Condition = condition;
        OnFalseDestination = onFalseDestination;
    }
}