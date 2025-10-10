namespace StoryGameMVC.Models;

public class VariableAssignment(string name, bool value)
{
    public string Name { get; private set; } = name;
    public bool Value { get; private set; } = value;
}