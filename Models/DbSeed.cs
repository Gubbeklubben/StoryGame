using System.Collections.ObjectModel;
using StoryGameMVC.DAL;

namespace StoryGameMVC.Models;

public class DbSeed
{
    public static void Seed(IApplicationBuilder app)
    {
        using var serviceScope = app.ApplicationServices.CreateScope();
        var context = serviceScope.ServiceProvider
            .GetRequiredService<StoryDbContext>();
        context.Database.EnsureDeleted(); // Start fresh
        context.Database.EnsureCreated();

        if (context.Stories.Any())
            return;

        // Create the root story act
        var rootAct = new StoryAct("The Dragon Encounter")
        {
            Description = "You encounter a fierce dragon. What will you do?",
            IsRoot = true
        };

        // Create follow-up acts
        var act2 = new StoryAct("Victory!")
        {
            Description = "You slay the dragon and emerge victorious!"
        };

        var act3 = new StoryAct("Defeat!")
        {
            Description = "You flee from the dragon, but your cowardice is noted."
        };

        var act4 = new StoryAct("Hero Ending!")
        {
            Description =
                "You bravery is impressive, but counts for nothing in the end."
        };

        var act5 = new StoryAct("Loser Ending!")
        {
            Description = "You fucking coward!"
        };

        // Create the story
        var story = new Story("The Brave Hero")
        {
            Description = "A story about bravery, choices, and consequences.",
        };
        story.StoryActs.Add(rootAct);
        story.StoryActs.Add(act2);
        story.StoryActs.Add(act3);
        story.StoryActs.Add(act4);
        story.StoryActs.Add(act5);
        context.Stories.Add(story);
        context.SaveChanges();

        // Update the GotoStoryAct statements with the correct IDs after saving
        var assignHeroBraveTrue = new Statement.AssignVariable("isHeroBrave", true);
        var assignHeroBraveFalse = new Statement.AssignVariable("isHeroBrave", false);
        var gotoAct2 = new Statement.GotoStoryAct(act2.StoryActId);
        var gotoAct3 = new Statement.GotoStoryAct(act3.StoryActId);
        
        var gotoEnding = new Statement.IfElse(
            new Expression.Variable("isHeroBrave"),
            [new Statement.GotoStoryAct(act4.StoryActId), new Statement.AssignVariable("justATest", true)],
            [new Statement.GotoStoryAct(act5.StoryActId)]
        );

        // Add choices to the root act
        var choice1 = new Choice("Choose to fight the dragon")
        {
            Statements = { assignHeroBraveTrue, gotoAct2 }
        };

        var choice2 = new Choice("Choose to flee the dragon")
        {
            Statements = { assignHeroBraveFalse, gotoAct3 }
        };
        var finalChoice = new Choice("Face your destiny")
        {
            Statements = { gotoEnding }
        };

        rootAct.Choices.Add(choice1);
        rootAct.Choices.Add(choice2);
        act2.Choices.Add(finalChoice);
        act3.Choices.Add(
            new Choice(finalChoice.Text)
            {
                Statements = { gotoEnding }
            });

        context.SaveChanges();
    }
}