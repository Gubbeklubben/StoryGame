using api.DAL;
using api.Models;
using api.Services;
using api.StaticAnalysis;
using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;

namespace api.Tests;

public sealed class StoryValidatorTests : IDisposable
{
    private readonly ITestOutputHelper _output;
    private readonly StoryDbContext _context;

    // Constructor runs once per test method
    public StoryValidatorTests(ITestOutputHelper output)
    {
        _output = output;
        var builder = new DbContextOptionsBuilder<StoryDbContext>();
        builder.UseInMemoryDatabase(Guid.NewGuid().ToString());
        
        // Context used to generate valid primary keys
        _context = new StoryDbContext(builder.Options);
        _context.Database.EnsureCreated();
    }
    
    private Story CreateStory()
    {
        var story = new Story
        {
            Title = "Test Story",
            Description = "Description",
        };
        _context.Stories.Add(story);
        _context.SaveChanges();
        return story;
    }

    private StoryAct CreateStoryAct(string title = "Test Story Act")
    {
        var storyAct = new StoryAct
        {
            Title = title,
            Description = "Description",
        };
        _context.StoryActs.Add(storyAct);
        _context.SaveChanges();
        return storyAct;
    }
    
    private Choice CreateChoice(string text)
    {
        var choice = new Choice
        {
            Text = text
        };
        _context.Choices.Add(choice);
        _context.SaveChanges();
        return choice;
    }

    private Result RunValidator(Story story)
    {
        var validator = new StoryValidator(new ChoiceCfgBuilder());
        var result = validator.Validate(story);
        
        _output.WriteLine(result.ToString());
        
        foreach (var err in result.Errors)
            _output.WriteLine(err.ToString());
        
        return result;
    }

    [Fact]
    public void TestEmptyMissingGotoInvalid()
    {
        var story = CreateStory();
        var act = CreateStoryAct();
        var choice = CreateChoice("Test");
        
        act.Choices.Add(choice);
        story.StoryActs.Add(act);
        story.RootStoryActId = act.StoryActId;
        _context.SaveChanges();

        var result = RunValidator(story);
        
        Assert.Single(result.Errors);
        Assert.False(result.IsValid);
        Assert.Equal(ErrorType.MissingGotoStoryActStatement, result.Errors.ToList()[0].ErrorType);
    }
    
    [Fact]
    public void TestNonEmptyMissingGotoInvalid()
    {
        var story = CreateStory();
        var act = CreateStoryAct();
        var choice = CreateChoice("Test");
        
        choice.Statements.Add(new Statement.AssignVariable("TestVar", true));
        act.Choices.Add(choice);
        story.StoryActs.Add(act);
        story.RootStoryActId = act.StoryActId;
        _context.SaveChanges();

        var result = RunValidator(story);
        
        Assert.Single(result.Errors);
        Assert.Equal(ErrorType.MissingGotoStoryActStatement, result.Errors.ToList()[0].ErrorType);
    }

    [Fact]
    public void TestSelfPointingGotoInvalid()
    {
        var story = CreateStory();
        var storyAct = CreateStoryAct();
        var choice = CreateChoice("Self pointing choice");
        
        choice.Statements.Add(new Statement.GotoStoryAct(storyAct.StoryActId));
        storyAct.Choices.Add(choice);
        story.StoryActs.Add(storyAct);
        story.RootStoryActId = storyAct.StoryActId;
        _context.SaveChanges();

        var result = RunValidator(story);

        Assert.Single(result.Errors);
        Assert.Equal(ErrorType.InvalidGotoStoryActStatement, result.Errors.ToList()[0].ErrorType);
    }

    [Fact]
    public void TestMissingRootActInvalid()
    {
        var story = CreateStory();
        var storyAct = CreateStoryAct();
        
        story.StoryActs.Add(storyAct);
        _context.SaveChanges();

        var result = RunValidator(story);
        var errorTypes = result.Errors.Select(error => error.ErrorType).ToHashSet();
        
        Assert.Equal(2, result.Errors.Count());
        Assert.Contains(ErrorType.MissingRootStoryAct, errorTypes);
        Assert.Contains(ErrorType.UnusedStoryAct, errorTypes);
    }
    
    [Fact]
    public void TestUnusedStoryActInvalid()
    {
        var story = CreateStory();
        var root = CreateStoryAct();
        var usedChild = CreateStoryAct("Used child");
        var unusedChild = CreateStoryAct("Abused child");
        var choice = CreateChoice("Used Child");
        
        // Go to self
        choice.Statements.Add(new Statement.GotoStoryAct(usedChild.StoryActId));
        root.Choices.Add(choice);
        story.StoryActs.Add(root);
        story.StoryActs.Add(usedChild);
        story.StoryActs.Add(unusedChild);
        story.RootStoryActId = root.StoryActId;
        _context.SaveChanges();
        
        var result =  RunValidator(story);
        
        Assert.Single(result.Errors);
        Assert.Equal(ErrorType.UnusedStoryAct, result.Errors.ToList()[0].ErrorType);
        Assert.Equal(unusedChild.StoryActId, result.Errors.ToList()[0].StoryActId);
    }

    [Fact]
    public void TestUnreachableStoryAct()
    {
        var story = CreateStory();
        var root = CreateStoryAct("Root");
        var child = CreateStoryAct("Child");
        var grandChild = CreateStoryAct("Grandchild");
        var childChoice = CreateChoice("Goto Grandchild");
        
        childChoice.Statements.Add(new Statement.GotoStoryAct(grandChild.StoryActId));
        child.Choices.Add(childChoice);
        story.StoryActs.Add(root);
        story.StoryActs.Add(child);
        story.StoryActs.Add(grandChild);
        story.RootStoryActId = root.StoryActId;
        _context.SaveChanges();

        var result = RunValidator(story);
        var errorTypes = result.Errors.Select(error => error.ErrorType).ToHashSet();
        
        Assert.Equal(2, result.Errors.Count());
        Assert.Contains(ErrorType.UnusedStoryAct, errorTypes);
        Assert.Contains(ErrorType.UnreachableStoryAct, errorTypes);
        
        var unreachableId = result.Errors
            .FirstOrDefault(error =>
                error.ErrorType == ErrorType.UnreachableStoryAct)!.StoryActId;
        
        Assert.Equal(grandChild.StoryActId, unreachableId);
    }

    [Fact]
    public void TestConditionalBranchMissingGotoInvalid()
    {
        var story = CreateStory();
        var root = CreateStoryAct();
        var child1 = CreateStoryAct();
        var child2 = CreateStoryAct();
        var choice1 = CreateChoice("Child1");
        
        choice1.Statements.Add(new Statement.AssignVariable("TestVar", true));
        choice1.Statements.Add(
            new Statement.IfElse(
                new Expression.Variable("TestVar"),
                [new Statement.GotoStoryAct(child1.StoryActId)],
                [new Statement.AssignVariable("Oops", new Expression.Variable("Oops"))])
            );

        var choice2 = CreateChoice("Child2");
        choice2.Statements.Add(new Statement.GotoStoryAct(child2.StoryActId));
        
        root.Choices.Add(choice1);
        root.Choices.Add(choice2);
        story.StoryActs.Add(root);
        story.StoryActs.Add(child1);
        story.StoryActs.Add(child2);
        story.RootStoryActId = root.StoryActId;
        _context.SaveChanges();
        
        var result =  RunValidator(story);
        
        Assert.Single(result.Errors);
        Assert.Equal(ErrorType.MissingGotoStoryActStatement, result.Errors.ToList()[0].ErrorType);
        Assert.Equal(root.StoryActId, result.Errors.ToList()[0].StoryActId);
    }
    
    [Fact]
    public void TestUnreachableStatementsInvalid()
    {
        var story =  CreateStory();
        var root = CreateStoryAct("Root");
        var child = CreateStoryAct("Child");
        var choice =  CreateChoice("Choice");
        
        choice.Statements.Add(new Statement.GotoStoryAct(child.StoryActId));
        choice.Statements.Add(new Statement.AssignVariable("x", true));
        
        root.Choices.Add(choice);
        story.StoryActs.Add(root);
        story.StoryActs.Add(child);
        story.RootStoryActId = root.StoryActId;
        _context.SaveChanges();
        
        var result = RunValidator(story);

        Assert.Single(result.Errors);
        Assert.Equal(ErrorType.UnreachableStatements, result.Errors.ToList()[0].ErrorType);
        Assert.Equal([1], result.Errors.ToList()[0].Path ?? []);
    }
    
    [Fact]
    public void TestValidStory()
    {
        var story = CreateStory();
        var root = CreateStoryAct("Root");
        var child1 =  CreateStoryAct("Child1");
        var child2 = CreateStoryAct("Child2");
        var child3 = CreateStoryAct("Child3");
        var grandchild1 = CreateStoryAct("Grandchild1");
        var end = CreateStoryAct("End");
        
        var choice1 =  CreateChoice("Choice1");
        var choice2 = CreateChoice("Choice2");
        var choice3 = CreateChoice("Choice3");
        var fastForward = CreateChoice("FastForward");
        var gotoGrandChild = CreateChoice("GotoGrandChild");
        var tryToGetToEnd = CreateChoice("TryToGetToEnd");
        
        choice1.Statements.Add(new Statement.AssignVariable("Child1Visited", true));
        choice1.Statements.Add(new Statement.GotoStoryAct(child1.StoryActId));
        choice2.Statements.Add(new Statement.GotoStoryAct(child2.StoryActId));
        choice3.Statements.Add(new Statement.GotoStoryAct(child3.StoryActId));
        fastForward.Statements.Add(new Statement.GotoStoryAct(end.StoryActId));
        gotoGrandChild.Statements.Add(new Statement.GotoStoryAct(grandchild1.StoryActId));
        tryToGetToEnd.Statements.Add(
            new Statement.IfElse(
                new Expression.Variable("Child1Visited"),
                [new Statement.GotoStoryAct(end.StoryActId)],
                [new Statement.GotoStoryAct(root.StoryActId)]));
        
        root.Choices.Add(choice1);
        root.Choices.Add(choice2);
        root.Choices.Add(choice3);
        root.Choices.Add(fastForward);
        child2.Choices.Add(gotoGrandChild);
        grandchild1.Choices.Add(tryToGetToEnd);
        
        story.StoryActs.Add(root);
        story.StoryActs.Add(child1);
        story.StoryActs.Add(child2);
        story.StoryActs.Add(child3);
        story.StoryActs.Add(grandchild1);
        story.StoryActs.Add(end);
        
        story.RootStoryActId = root.StoryActId;
        _context.SaveChanges();
        
        var result = RunValidator(story);
        
        Assert.Empty(result.Errors);
        Assert.True(result.IsValid);
    }
    
    // Dispose runs once per test method
    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}