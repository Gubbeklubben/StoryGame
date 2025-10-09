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

        // Create a richer demo story
        var demo = new Story
        {
            Title = "Dummy",
            Description = "A short adventure: find the ancient relic hidden in the hills. Choices lead to discovery or disaster."
        };
        context.Stories.Add(demo);
        context.SaveChanges();

        // Create acts (save before wiring links so IDs are available)
        var prologue = new StoryAct
        {
            Title = "Prologue: A Call to Adventure",
            Description = "An elder asks you to recover a lost relic. You prepare and set out."
        };
        var crossroads = new StoryAct
        {
            Title = "Crossroads",
            Description = "You reach a fork in the road: one path leads through the shadowed forest, the other climbs the rocky mountain."
        };
        var forestPath = new StoryAct
        {
            Title = "Forest Path",
            Description = "Tall trees and whispering wind. Something glints between the roots ahead."
        };
        var oldCabin = new StoryAct
        {
            Title = "Old Cabin",
            Description = "An abandoned cabin. Inside you might find clues — or traps."
        };
        var hiddenCave = new StoryAct
        {
            Title = "Hidden Cave",
            Description = "A narrow entrance opens to a cavern lined with markings. The relic may be near."
        };
        var mountainRoute = new StoryAct
        {
            Title = "Mountain Route",
            Description = "The slope is steep and exposed. The air grows thin and the weather unpredictable."
        };
        var endingGood = new StoryAct
        {
            Title = "Ending: Relic Restored",
            Description = "You recover the relic and return a hero. The village celebrates."
        };
        var endingBad = new StoryAct
        {
            Title = "Ending: Lost Forever",
            Description = "You are turned back or lost; the relic remains hidden and the tale ends in regret."
        };

        context.StoryActs.AddRange(new[] { prologue, crossroads, forestPath, oldCabin, hiddenCave, mountainRoute, endingGood, endingBad });
        context.SaveChanges();

        // Set root entry
        demo.RootStoryActId = prologue.StoryActId;

        // Prologue -> Crossroads
        var pToCross = new Link("Head to the Crossroads");
        pToCross.Branches.Add(new Branch(destinationId: crossroads.StoryActId, priority: 0, condition: null));
        prologue.Links.Add(pToCross);

        // Crossroads -> ForestPath and MountainRoute
        var crossToForest = new Link("Take the forest path");
        crossToForest.Branches.Add(new Branch(destinationId: forestPath.StoryActId, priority: 0, condition: null));
        var crossToMountain = new Link("Climb the mountain route");
        crossToMountain.Branches.Add(new Branch(destinationId: mountainRoute.StoryActId, priority: 0, condition: null));
        crossroads.Links.Add(crossToForest);
        crossroads.Links.Add(crossToMountain);

        // ForestPath -> OldCabin or HiddenCave (two choices)
        var forestToCabin = new Link("Investigate the glint between the roots.");
        forestToCabin.Branches.Add(new Branch(destinationId: oldCabin.StoryActId, priority: 0, condition: null));
        
        var forestToCave = new Link("Ignore it and push onward toward the cave.");
        forestToCave.Branches.Add(new Branch(destinationId: hiddenCave.StoryActId, priority: 0, condition: null));
        
        forestPath.Links.Add(forestToCabin);
        forestPath.Links.Add(forestToCave);

        // OldCabin -> HiddenCave (finding a clue leads onward)
        var cabinToCave = new Link("Search the cabin and follow the clue");
        cabinToCave.Branches.Add(new Branch(destinationId: hiddenCave.StoryActId, priority: 0, condition: null));
        oldCabin.Links.Add(cabinToCave);

        // MountainRoute -> HiddenCave or EndingBad (dangerous attempt)
        var mountainToCave = new Link("Carefully search the mountain ledges for a path.");
        mountainToCave.Branches.Add(new Branch(destinationId: hiddenCave.StoryActId, priority: 0, condition: null));
        
        var mountainTurnBack = new Link("The weather is turning. It's too risky, turn back.");
        mountainTurnBack.Branches.Add(new Branch(destinationId: endingBad.StoryActId, priority: 0, condition: null));
        
        mountainRoute.Links.Add(mountainToCave);
        mountainRoute.Links.Add(mountainTurnBack);

        // HiddenCave -> Good or Bad ending (multiple branches represent different outcomes)
        var caveCareful = new Link("Approach the relic pedestal with caution.");
        caveCareful.Branches.Add(new Branch(destinationId: endingGood.StoryActId, priority: 0, condition: null));
        
        var caveRush = new Link("Rush in and grab the relic!");
        caveRush.Branches.Add(new Branch(destinationId: endingBad.StoryActId, priority: 0, condition: null));
        
        hiddenCave.Links.Add(caveCareful);
        hiddenCave.Links.Add(caveRush);

        context.SaveChanges();
    }
}