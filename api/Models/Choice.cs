namespace api.Models;

public class Choice
{
    public int ChoiceId { get; private set; }  // private setter for EF Core
    public required string Text { get; set; }
    public IList<Statement> Statements { get; set; } = [];
    public int StoryActId { get; private set; }  // FK
    public StoryAct StoryAct { get; private set; } = null!;  // nav prop
}