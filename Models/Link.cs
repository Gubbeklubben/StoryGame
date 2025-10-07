namespace StoryGameMVC.Models;

public class Link
{
    public int LinkId { get; private set; }
    public string Text { get; init; }
    
    public int SourceId { get; private set; }
    public StoryAct Source { get; private set; } = null!;

    public readonly ICollection<Branch> Branches = new List<Branch>();

    public Link(string text)
    {
        Text = text;
    }
}