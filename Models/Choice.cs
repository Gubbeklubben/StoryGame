using System.ComponentModel.DataAnnotations;

namespace StoryGameMVC.Models;

public class Choice(string text)
{
    [Required]
    public string Text { get; set; } = text;
    public ICollection<Statement> Statements { get; private set; } =  new List<Statement>();
}