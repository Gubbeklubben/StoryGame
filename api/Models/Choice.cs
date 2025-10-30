namespace StoryGameMVC.Models;

public class Choice
{
    public int ChoiceId { get; private set; }  // private setter for EF Core
    public required string Text { get; set; }
    public ICollection<Statement> Statements { get; set; } = [];
}