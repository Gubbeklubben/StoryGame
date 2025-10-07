namespace StoryGameMVC.Models;

public class Branch
{
    public int DestinationId { get; set; }
    public StoryAct? Destination { get; private set; }
    public int Priority { get; set; }
    public Condition? Condition { get; set; }
    
    private Branch() { }  // EF Core

    public Branch(int destinationId, int priority, Condition? condition)
    {
        DestinationId = destinationId;
        Priority = priority;
        Condition = condition;
    }
}