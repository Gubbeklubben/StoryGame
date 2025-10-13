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

        var demoStory = new Story("The Hero's Journey")
        {
            Description = "A tale of choices, challenges, and consequences."
        };
        context.Stories.Add(demoStory);

        // Create story acts
        var rootAct = new StoryAct("The Beginning")
        {
            Description = "You wake up in a small village surrounded by dense forests."
        };
        var exploreForestAct = new StoryAct("Explore the Forest")
        {
            Description = "You venture into the forest, where danger and mystery await."
        };
        var visitVillageElderAct = new StoryAct("Visit the Village Elder")
        {
            Description = "You decide to visit the wise elder in the village."
        };
        var encounterBeastAct = new StoryAct("Encounter a Beast")
        {
            Description = "You encounter a ferocious beast in the forest. Will you fight or flee?"
        };
        var treasureRoomAct = new StoryAct("Find a Treasure Room")
        {
            Description = "You discover a treasure room deep in the forest, filled with gold."
        };
        var defeatBeastAct = new StoryAct("Defeat the Beast")
        {
            Description = "You defeat the beast in an epic battle and gain its treasure."
        };
        var fleeToVillageAct = new StoryAct("Flee to the Village")
        {
            Description = "You flee from the beast and return to the safety of the village."
        };
        var elderGuidanceAct = new StoryAct("The Elder's Wisdom")
        {
            Description = "The elder provides wisdom that might help you in your journey."
        };
        var mysteriousLoopAct = new StoryAct("Lost in the Loop")
        {
            Description = "You find yourself in a mysterious time loop, repeating the same events."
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
        var rootToForestLink = new Link("Explore the forest", exploreForestAct.StoryActId);
        var rootToElderLink = new Link("Visit the village elder", visitVillageElderAct.StoryActId);
        rootAct.Links.Add(rootToForestLink);
        rootAct.Links.Add(rootToElderLink);

        // Links for "Explore the Forest"
        var forestToBeastLink = new Link("Go deeper into the forest", encounterBeastAct.StoryActId)
        {
            Condition = new Condition("HasTorch"), // Requires "HasTorch" to proceed
        };
        var forestToTreasureLink = new Link("Search for treasure", treasureRoomAct.StoryActId);
        exploreForestAct.Links.Add(forestToBeastLink);
        exploreForestAct.Links.Add(forestToTreasureLink);

        // Links for "Encounter a Beast"
        var beastToFightLink = new Link("Fight the beast", defeatBeastAct.StoryActId)
        {
            Condition = new Condition("HasSword"), // Requires "HasSword" to fight
            SideEffects = { new VariableAssignment("BeastDefeated", true) }
        };
        var beastToFleeLink = new Link("Flee to the village", fleeToVillageAct.StoryActId);
        encounterBeastAct.Links.Add(beastToFightLink);
        encounterBeastAct.Links.Add(beastToFleeLink);

        // --- Adventure 2: The Lost Kingdom ---
        var lostKingdomStory = new Story("The Lost Kingdom")
        {
            Description = "Embark on a classic hero's journey to reclaim the lost kingdom."
        };
        context.Stories.Add(lostKingdomStory);

        // Acts
        var lk_start = new StoryAct("Awakening in Ruins")
        {
            Description = "You awaken in the ruins of your homeland, the kingdom lost to darkness. You see a stranger in the shadows."
        };
        var lk_callToAdventure = new StoryAct("Call to Adventure")
        {
            Description = "A mysterious stranger offers you a quest to reclaim the kingdom."
        };
        var lk_refuseCall = new StoryAct("Refuse the Call")
        {
            Description = "You hesitate, fearing the dangers ahead."
        };
        var lk_meetMentor = new StoryAct("Meet the Mentor")
        {
            Description = "A wise mentor teaches you the secrets of heroism."
        };
        var lk_crossThreshold = new StoryAct("Cross the Threshold")
        {
            Description = "You leave the ruins and enter the wild lands."
        };
        var lk_roadTrials = new StoryAct("Road of Trials")
        {
            Description = "You face monsters, puzzles, and temptations."
        };
        var lk_allyJoin = new StoryAct("An Ally Joins")
        {
            Description = "A loyal companion joins your quest."
        };
        var lk_enemyReveal = new StoryAct("Enemy Revealed")
        {
            Description = "The true villain behind the kingdom's fall is revealed."
        };
        var lk_approachCave = new StoryAct("Approach the Dark Cave")
        {
            Description = "You approach the villain's lair, a cave of shadows."
        };
        var lk_crisis = new StoryAct("Crisis: Temptation or Sacrifice")
        {
            Description = "You must choose: accept a tempting offer or make a great sacrifice."
        };
        var lk_treasure = new StoryAct("Claim the Treasure")
        {
            Description = "You claim the magical artifact needed to restore the kingdom."
        };
        var lk_return = new StoryAct("Return and Restore")
        {
            Description = "You return home and restore the kingdom, changed forever."
        };
        var lk_failure = new StoryAct("Fall into Darkness")
        {
            Description = "You fail the quest and the kingdom remains lost."
        };

        context.StoryActs.AddRange(
            lk_start, lk_callToAdventure, lk_refuseCall, lk_meetMentor, lk_crossThreshold,
            lk_roadTrials, lk_allyJoin, lk_enemyReveal, lk_approachCave, lk_crisis,
            lk_treasure, lk_return, lk_failure
        );
        context.SaveChanges();

        // Set root act
        lostKingdomStory.RootStoryActId = lk_start.StoryActId;
        context.SaveChanges();

        // Branching links
        lk_start.Links.Add(new Link("Speak to the stranger", lk_callToAdventure.StoryActId));
        lk_start.Links.Add(new Link("Ignore the stranger", lk_refuseCall.StoryActId));

        lk_callToAdventure.Links.Add(new Link("Accept the quest", lk_meetMentor.StoryActId));
        lk_callToAdventure.Links.Add(new Link("Refuse the quest", lk_refuseCall.StoryActId));

        lk_refuseCall.Links.Add(new Link("Change your mind", lk_meetMentor.StoryActId));
        lk_refuseCall.Links.Add(new Link("Leave the ruins", lk_crossThreshold.StoryActId));

        lk_meetMentor.Links.Add(new Link("Begin your journey", lk_crossThreshold.StoryActId));
        lk_meetMentor.Links.Add(new Link("Ask for more training", lk_roadTrials.StoryActId)
        {
            Condition = new Condition("HasPatience")
        });

        lk_crossThreshold.Links.Add(new Link("Face the trials", lk_roadTrials.StoryActId));
        lk_crossThreshold.Links.Add(new Link("Seek an ally", lk_allyJoin.StoryActId));

        lk_roadTrials.Links.Add(new Link("Defeat a monster", lk_enemyReveal.StoryActId)
        {
            Condition = new Condition("HasSword")
        });
        lk_roadTrials.Links.Add(new Link("Solve a puzzle", lk_allyJoin.StoryActId));
        lk_roadTrials.Links.Add(new Link("Fall to temptation", lk_failure.StoryActId));

        lk_allyJoin.Links.Add(new Link("Confront the villain", lk_enemyReveal.StoryActId));
        lk_allyJoin.Links.Add(new Link("Explore the cave", lk_approachCave.StoryActId));

        lk_enemyReveal.Links.Add(new Link("Approach the cave", lk_approachCave.StoryActId));
        lk_enemyReveal.Links.Add(new Link("Retreat", lk_failure.StoryActId));

        lk_approachCave.Links.Add(new Link("Resist temptation", lk_crisis.StoryActId));
        lk_approachCave.Links.Add(new Link("Accept villain's offer", lk_failure.StoryActId));

        lk_crisis.Links.Add(new Link("Make the sacrifice", lk_treasure.StoryActId)
        {
            SideEffects = { new VariableAssignment("HeroSacrifice", true) }
        });
        lk_crisis.Links.Add(new Link("Accept temptation", lk_failure.StoryActId));

        lk_treasure.Links.Add(new Link("Return home", lk_return.StoryActId));
        lk_treasure.Links.Add(new Link("Stay in the wilds", lk_failure.StoryActId));

        lk_return.Links.Add(new Link("Fall to corruption", lk_failure.StoryActId));
        lk_return.Links.Add(new Link("Rule wisely", lk_start.StoryActId)
        {
            Condition = new Condition("HeroSacrifice")
        }); // Loop: replay as wise ruler

        context.SaveChanges();
    }
}