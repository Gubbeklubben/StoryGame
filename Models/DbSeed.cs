namespace StoryGameMVC.Models;

public class DbSeed
{
    public static void Seed(IApplicationBuilder app)
    {
        using var serviceScope = app.ApplicationServices.CreateScope();
        var context = serviceScope.ServiceProvider
            .GetRequiredService<AppDbContext>();
        context.Database.EnsureDeleted(); // Start fresh
        context.Database.EnsureCreated();

        if (context.Stories.Any())
            return;

        // Create story
        var demoStory = new Story
        {
            Title = "The Hero's Journey",
            Description = "A tale of choices, challenges, and consequences."
        };
        context.Stories.Add(demoStory);

        // Create story acts
        var rootAct = new StoryAct
        {
            Title = "The Beginning",
            Description =
                "You wake up in a small village surrounded by dense forests."
        };

        var exploreForestAct = new StoryAct
        {
            Title = "Explore the Forest",
            Description =
                "You venture into the forest, where danger and mystery await."
        };

        var visitVillageElderAct = new StoryAct
        {
            Title = "Visit the Village Elder",
            Description = "You decide to visit the wise elder in the village."
        };

        var encounterBeastAct = new StoryAct
        {
            Title = "Encounter a Beast",
            Description =
                "You encounter a ferocious beast in the forest. Will you fight or flee?"
        };

        var treasureRoomAct = new StoryAct
        {
            Title = "Find a Treasure Room",
            Description =
                "You discover a treasure room deep in the forest, filled with gold."
        };

        var defeatBeastAct = new StoryAct
        {
            Title = "Defeat the Beast",
            Description =
                "You defeat the beast in an epic battle and gain its treasure."
        };

        var fleeToVillageAct = new StoryAct
        {
            Title = "Flee to the Village",
            Description =
                "You flee from the beast and return to the safety of the village."
        };

        var elderGuidanceAct = new StoryAct
        {
            Title = "The Elder's Wisdom",
            Description =
                "The elder provides wisdom that might help you in your journey."
        };

        var mysteriousLoopAct = new StoryAct
        {
            Title = "Lost in the Loop",
            Description =
                "You find yourself in a mysterious time loop, repeating the same events."
        };

        // Add the story acts to the database
        context.StoryActs.AddRange(
            rootAct,
            exploreForestAct,
            visitVillageElderAct,
            encounterBeastAct,
            treasureRoomAct,
            defeatBeastAct,
            fleeToVillageAct,
            elderGuidanceAct,
            mysteriousLoopAct
        );
        context.SaveChanges();

        // Assign the root story act for the story
        demoStory.RootStoryActId = rootAct.StoryActId;
        context.SaveChanges();

        // Create links between story acts
        var rootToForestLink =
            new Link("Explore the forest", exploreForestAct.StoryActId);
        var rootToElderLink = new Link("Visit the village elder",
            visitVillageElderAct.StoryActId);

        rootAct.Links.Add(rootToForestLink);
        rootAct.Links.Add(rootToElderLink);

        // Links for "Explore the Forest"
        var forestToBeastLink = new Link("Go deeper into the forest",
            encounterBeastAct.StoryActId)
        {
            Condition =
                new Condition("HasTorch"), // Requires "HasTorch" to proceed
        };

        var forestToTreasureLink = new Link("Search for treasure",
            treasureRoomAct.StoryActId);
        exploreForestAct.Links.Add(forestToBeastLink);
        exploreForestAct.Links.Add(forestToTreasureLink);

        // Links for "Encounter a Beast"
        var beastToFightLink =
            new Link("Fight the beast", defeatBeastAct.StoryActId)
            {
                Condition =
                    new Condition("HasSword"), // Requires "HasSword" to fight
                SideEffects =
                {
                    new VariableAssignment("BeastDefeated", true)
                } // Update environment
            };

        var beastToFleeLink = new Link("Flee to the village",
            fleeToVillageAct.StoryActId);
        encounterBeastAct.Links.Add(beastToFightLink);
        encounterBeastAct.Links.Add(beastToFleeLink);

        context.SaveChanges();
    }
}

// Links for "Visit the Village Elder"