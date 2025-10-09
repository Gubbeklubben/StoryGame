namespace StoryGameMVC.Models;

public class Condition
{
    public string Name { get; private set; }  = string.Empty;

    private Condition() {}  // EF Core

    public Condition(string name)
    {
        Name = name;
    }
}