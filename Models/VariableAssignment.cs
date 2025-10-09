namespace StoryGameMVC.Models;

public class VariableAssignment
{
    public string Name { get; private set; }  = string.Empty;
    public bool Value { get; private set; }

    private VariableAssignment() {}  // EF Core

    public VariableAssignment(string name, bool value)
    {
        Name = name;
        Value = value;
    }
}