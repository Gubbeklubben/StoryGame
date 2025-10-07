namespace StoryGameMVC.Models;

public class DbSeed
{
    public static void Seed(IApplicationBuilder app)
    {
        using var serviceScope = app.ApplicationServices.CreateScope();
        var context = serviceScope.ServiceProvider.GetRequiredService<AppDbContext>();
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        if (context.Stories.Any())
            return;

        var demo = new Story
        {
            Title = "Dummy",
            Description = "This is a dummy story."
        };
        context.Stories.Add(demo);
        context.SaveChanges();
        
        var rootAct = new StoryAct
        {
            Title = "Root",
            Description = "This is the root story act."
        };
        var childOne = new StoryAct
        {
            Title = "Root's first child",
            Description = "This is some child of root"
        };
        var childTwo = new StoryAct
        {
            Title = "Root's second child",
            Description = "This is some other child of root"
        };
        var grandChild = new StoryAct
        {
            Title = "Root's GrandChild",
            Description = "This is some grandchild of root"
        };
        context.StoryActs.Add(rootAct);
        context.StoryActs.Add(childOne);
        context.StoryActs.Add(childTwo);
        context.StoryActs.Add(grandChild);
        
        context.SaveChanges();
        demo.RootStoryActId = rootAct.StoryActId;

        var rootToChildOne = new Link("Go to child one");
        rootToChildOne.Branches.Add(new Branch(
            destinationId: childOne.StoryActId,
            priority: 0,
            condition: null));
        
        var rootToChildTwo = new Link("Go to child two");
        rootToChildTwo.Branches.Add(new Branch(
            destinationId: childTwo.StoryActId,
            priority: 0,
            condition: null));
        
        rootAct.Links.Add(rootToChildOne);
        rootAct.Links.Add(rootToChildTwo);
        
        var childOneToGrandChild = new Link("Go to grand child");
        childOneToGrandChild.Branches.Add(new Branch(
            destinationId: grandChild.StoryActId,
            priority: 0,
            condition: null));
        
        childOne.Links.Add(childOneToGrandChild);
        context.SaveChanges();
    }
}