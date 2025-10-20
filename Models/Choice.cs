namespace StoryGameMVC.Models;

public class Choice
{
    public int ChoiceId { get; private set; }  // private setter for EF Core
    public string Text { get; set; } = string.Empty;
    public ICollection<Statement> Statements { get; set; } = [];
}