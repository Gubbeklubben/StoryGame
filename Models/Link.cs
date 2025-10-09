namespace StoryGameMVC.Models;

public class Link
{
    public int LinkId { get; private set; }
    public string Text { get; init; }
    
    // navigation prop back to parent act
    public int SourceId { get; private set; }
    public StoryAct Source { get; private set; } = null!;

    public int DefaultDestinationId { get; private set; }
    public StoryAct DefaultDestination { get; private set; } = null!;

    public Condition? Condition;
    public int? ConditionalDestinationId { get; private set; }
    public StoryAct? ConditionalDestination { get; private set; }

    public ICollection<VariableAssignment>
        SideEffects { get; private set; } = new List<VariableAssignment>();

    public Link(string text, int defaultDestinationId)
    {
        Text = text;
        DefaultDestinationId = defaultDestinationId;
    }
}