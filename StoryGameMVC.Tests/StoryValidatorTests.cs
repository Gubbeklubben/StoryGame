using StoryGameMVC.Models;
using StoryGameMVC.Models.Validation;
using StoryGameMVC.Services;
using Xunit.Abstractions;

namespace StoryGameMVC.Tests;

public class StoryValidatorTests(ITestOutputHelper output)
{
    private static Story CreateStory()
    {
        return new Story
        {
            StoryId = 0,
            Title = "Test Story",
            Description = "Test Story Description",
        };
    }

    private static StoryAct CreateStoryAct(int storyActId)
    {
        return new StoryAct
        {
            StoryActId = storyActId,
            Title = "Test StoryAct",
            Description = "Test StoryAct Description",
        };
    }

    private ValidationReport RunValidator(Story story)
    {
        var validator = new StoryValidator();
        var report = validator.Validate(story);
        
        output.WriteLine(report.ToString());

        foreach (var line in validator.Debug)
        {
            output.WriteLine(line);
        }
        foreach (var err in report.Errors)
            output.WriteLine(err.ToString());
        
        return report;
    }

    [Fact]
    public void TestEmptyMissingGotoInvalid()
    {
        var story = CreateStory();
        var act = CreateStoryAct(0);
        
        act.Choices.Add(new Choice {Text = "Test"});
        story.StoryActs.Add(act);
        
        story.RootStoryActId = act.StoryActId;

        var report = RunValidator(story);
        
        Assert.Single(report.Errors);
        Assert.False(report.IsStoryValid, "Empty sequence of statements is not valid");
        Assert.Equal(ErrorCode.MissingGotoStatement, report.Errors.ToList()[0].ErrorCode);
    }
    
    [Fact]
    public void TestNonEmptyMissingGotoInvalid()
    {
        var story = CreateStory();
        var act = CreateStoryAct(0); 
        
        var choice = new Choice {Text = "Test"};
        // Avoid VariableAssignedNotRead error
        choice.Statements.Add(new Statement.AssignVariable("TestVar", new Expression.Variable("TestVar")));
        
        act.Choices.Add(choice);
        story.StoryActs.Add(act);
        
        story.RootStoryActId = act.StoryActId;

        var report = RunValidator(story);
        
        Assert.Single(report.Errors);
        Assert.False(report.IsStoryValid, "A sequence of statements must have exactly one goto statement");
        Assert.Equal(ErrorCode.MissingGotoStatement, report.Errors.ToList()[0].ErrorCode);
    }


    [Fact]
    public void TestConflictingGotoStatementsInvalid()
    {
        var story = CreateStory();
        var root = CreateStoryAct(0);
        var child1 = CreateStoryAct(1);
        var child2 = CreateStoryAct(2);
        
        var choice = new Choice {Text = "Test"};
        choice.Statements.Add(new Statement.GotoStoryAct(child1.StoryActId));
        choice.Statements.Add(new Statement.GotoStoryAct(child2.StoryActId));

        root.Choices.Add(choice);
        
        story.StoryActs.Add(root);
        story.StoryActs.Add(child1);
        story.StoryActs.Add(child2);
        
        story.RootStoryActId = root.StoryActId;
        
        var report = RunValidator(story);

        Assert.Single(report.Errors);
        Assert.False(report.IsStoryValid, "A sequence of statements must execute exactly one goto statement");
        Assert.Equal(ErrorCode.ConflictingGotoStatements,  report.Errors.ToList()[0].ErrorCode);
    }


    [Fact]
    public void TestVarAssignNotReadInvalid()
    {
        var story = CreateStory();
        var act = CreateStoryAct(0);
        var choice = new Choice {Text = "Test"};
        
        // Go to self is the explicit way of not having a goto act, and is valid
        choice.Statements.Add(new Statement.GotoStoryAct(act.StoryActId));
        choice.Statements.Add(new Statement.AssignVariable("TestVar", true));
        
        act.Choices.Add(choice);
        story.StoryActs.Add(act);
        
        story.RootStoryActId = act.StoryActId;
        
        var report = RunValidator(story);
        
        Assert.Single(report.Errors);
        Assert.False(report.IsStoryValid, "Any variable assigned must be read at least once");
        Assert.Equal(ErrorCode.VariableAssignedNotRead, report.Errors.ToList()[0].ErrorCode);
    }

    [Fact]
    public void TestVarReadNotAssignedInvalid()
    {
        var story = CreateStory();
        var act = CreateStoryAct(0);
        var choice = new Choice {Text = "Test"};
        
        // Go to self is the explicit way of not having a goto act, and is valid
        choice.Statements.Add(new Statement.GotoStoryAct(act.StoryActId));
        // Avoid VariableAssignedNotRead error
        choice.Statements.Add(new Statement.AssignVariable("TestVar", new Expression.Variable("TestVar")));
        // Provoke VariableReadNotAssigned error
        choice.Statements.Add(new Statement.AssignVariable("TestVar", new Expression.Variable("Undefined")));

        act.Choices.Add(choice);
        story.StoryActs.Add(act);
        
        story.RootStoryActId = act.StoryActId;
        
        var report = RunValidator(story);
        
        Assert.Single(report.Errors);
        Assert.False(report.IsStoryValid, "Any variable read must be assigned at least once");
        Assert.Equal(ErrorCode.VariableReadNotAssigned, report.Errors.ToList()[0].ErrorCode);
    }


    [Fact]
    public void TestIsolatedStoryActInvalid()
    {
        var story = CreateStory();
        var root = CreateStoryAct(0);
        var isolatedChild = CreateStoryAct(1);
        
        var choice = new Choice {Text = "Test"};
        // Go to self
        choice.Statements.Add(new Statement.GotoStoryAct(root.StoryActId));
        root.Choices.Add(choice);
        
        story.StoryActs.Add(root);
        story.StoryActs.Add(isolatedChild);
        
        story.RootStoryActId = root.StoryActId;
        
        var report =  RunValidator(story);
        
        Assert.Single(report.Errors);
        Assert.False(report.IsStoryValid, "Any story act must be reachable");
        Assert.Equal(ErrorCode.IsolatedStoryAct, report.Errors.ToList()[0].ErrorCode);
    }


    [Fact]
    public void TestConditionalBranchMissingGotoInvalid()
    {
        var story = CreateStory();
        var root = CreateStoryAct(0);
        var child1 = CreateStoryAct(1);
        var child2 = CreateStoryAct(2);
        
        var choice1 = new Choice {Text = "Child1"};
        choice1.Statements.Add(new Statement.AssignVariable("TestVar", true));
        choice1.Statements.Add(
            new Statement.IfElse(
                new Expression.Variable("TestVar"),
                [new Statement.GotoStoryAct(child1.StoryActId)],
                [new Statement.AssignVariable("Oops", new Expression.Variable("Oops"))])
            );
        
        var choice2 = new  Choice {Text = "Child2"};
        choice2.Statements.Add(new Statement.GotoStoryAct(child2.StoryActId));
        
        root.Choices.Add(choice1);
        root.Choices.Add(choice2);
        
        story.StoryActs.Add(root);
        story.StoryActs.Add(child1);
        story.StoryActs.Add(child2);
        
        story.RootStoryActId = root.StoryActId;
        
        var report =  RunValidator(story);
        
        Assert.Single(report.Errors);
        Assert.False(report.IsStoryValid, "Any conditional branch must have a goto act");
        Assert.Equal(ErrorCode.MissingGotoStatement, report.Errors.ToList()[0].ErrorCode);
    }


    [Fact]
    public void TestOuterGotoPlusConditionalGotoInvalid()
    {
        var story = CreateStory();
        var root = CreateStoryAct(0);
        
        var choice = new Choice {Text = "Test"};
        choice.Statements.Add(new Statement.AssignVariable("TestVar", true));
        choice.Statements.Add(new Statement.GotoStoryAct(root.StoryActId));
        choice.Statements.Add(
            new Statement.IfElse(
                new Expression.Variable("TestVar"),
                [new Statement.GotoStoryAct(root.StoryActId)],
                [new Statement.GotoStoryAct(root.StoryActId)]));
        
        root.Choices.Add(choice);
        story.StoryActs.Add(root);
        story.RootStoryActId = root.StoryActId;
        
        var report =   RunValidator(story);
        
        Assert.Equal(2, report.Errors.Count());  // Error in both branches
        Assert.False(report.IsStoryValid, "A sequence of statements must execute exactly one goto statement");
        Assert.Equal(ErrorCode.ConflictingGotoStatements, report.Errors.ToList()[0].ErrorCode);
    }
}