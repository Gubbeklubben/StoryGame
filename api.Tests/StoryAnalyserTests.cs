using api.DAL;
using api.Models;
using api.Services;
using api.StaticAnalysis;
using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;

namespace api.Tests;

public sealed class StoryAnalyserTests : IDisposable
{
    private readonly ITestOutputHelper _output;
    private readonly StoryDbContext _context;

    // Constructor runs once per test method
    public StoryAnalyserTests(ITestOutputHelper output)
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

    private Act CreateAct(string title = "Test Story Act")
    {
        var act = new Act
        {
            Title = title,
            Description = "Description",
        };
        _context.Acts.Add(act);
        _context.SaveChanges();
        return act;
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

    private IReadOnlyList<Error> Analyse(Story story)
    {
        var storyAnalyser = new StoryAnalyser(new ChoiceCfgBuilder());
        var errors = storyAnalyser.Analyse(story);
        
        foreach (var err in errors)
            _output.WriteLine(err.ToString());
        
        return errors;
    }

    [Fact]
    public void TestEmptyMissingGotoInvalid()
    {
        var story = CreateStory();
        var act = CreateAct();
        var choice = CreateChoice("Test");
        
        act.Choices.Add(choice);
        story.Acts.Add(act);
        story.RootActId = act.ActId;
        _context.SaveChanges();

        var errors = Analyse(story);
        
        Assert.Single(errors);
        Assert.Equal(ErrorType.MissingGotoActStatement, errors[0].ErrorType);
    }
    
    [Fact]
    public void TestNonEmptyMissingGotoInvalid()
    {
        var story = CreateStory();
        var act = CreateAct();
        var choice = CreateChoice("Test");
        
        choice.Statements.Add(new AssignVariable("TestVar", true));
        act.Choices.Add(choice);
        story.Acts.Add(act);
        story.RootActId = act.ActId;
        _context.SaveChanges();

        var errors = Analyse(story);
        
        Assert.Single(errors);
        Assert.Equal(ErrorType.MissingGotoActStatement, errors[0].ErrorType);
    }

    [Fact]
    public void TestSelfPointingGotoInvalid()
    {
        var story = CreateStory();
        var act = CreateAct();
        var choice = CreateChoice("Self pointing choice");
        
        choice.Statements.Add(new GotoAct(act.ActId));
        act.Choices.Add(choice);
        story.Acts.Add(act);
        story.RootActId = act.ActId;
        _context.SaveChanges();

        var errors = Analyse(story);

        Assert.Single(errors);
        Assert.Equal(ErrorType.InvalidGotoActStatement, errors[0].ErrorType);
    }

    [Fact]
    public void TestMissingRootActInvalid()
    {
        var story = CreateStory();
        var act = CreateAct();
        
        story.Acts.Add(act);
        _context.SaveChanges();

        var errors = Analyse(story);
        var errorTypes = errors.Select(error => error.ErrorType).ToHashSet();
        
        Assert.Equal(2, errors.Count);
        Assert.Contains(ErrorType.MissingRootAct, errorTypes);
        Assert.Contains(ErrorType.UnusedAct, errorTypes);
    }
    
    [Fact]
    public void TestUnusedActInvalid()
    {
        var story = CreateStory();
        var root = CreateAct();
        var usedChild = CreateAct("Used child");
        var unusedChild = CreateAct("Abused child");
        var choice = CreateChoice("Used Child");
        
        choice.Statements.Add(new GotoAct(usedChild.ActId));
        root.Choices.Add(choice);
        story.Acts.Add(root);
        story.Acts.Add(usedChild);
        story.Acts.Add(unusedChild);
        story.RootActId = root.ActId;
        _context.SaveChanges();
        
        var errors =  Analyse(story);
        
        Assert.Single(errors);
        Assert.Equal(ErrorType.UnusedAct, errors[0].ErrorType);
        Assert.Equal(unusedChild.ActId, errors[0].ActId);
    }

    [Fact]
    public void TestUnreachableAct()
    {
        var story = CreateStory();
        var root = CreateAct("Root");
        var child = CreateAct("Child");
        var grandChild = CreateAct("Grandchild");
        var childChoice = CreateChoice("Goto Grandchild");
        
        childChoice.Statements.Add(new GotoAct(grandChild.ActId));
        child.Choices.Add(childChoice);
        story.Acts.Add(root);
        story.Acts.Add(child);
        story.Acts.Add(grandChild);
        story.RootActId = root.ActId;
        _context.SaveChanges();

        var errors = Analyse(story);
        var errorTypes = errors.Select(error => error.ErrorType).ToHashSet();
        
        Assert.Equal(2, errors.Count);
        Assert.Contains(ErrorType.UnusedAct, errorTypes);
        Assert.Contains(ErrorType.UnreachableAct, errorTypes);
        
        var unreachableId = errors.FirstOrDefault(error =>
                error.ErrorType == ErrorType.UnreachableAct)!.ActId;
        
        Assert.Equal(grandChild.ActId, unreachableId);
    }

    [Fact]
    public void TestConditionalBranchMissingGotoInvalid()
    {
        var story = CreateStory();
        var root = CreateAct();
        var child1 = CreateAct();
        var child2 = CreateAct();
        var choice1 = CreateChoice("Child1");
        
        choice1.Statements.Add(new AssignVariable("TestVar", true));
        choice1.Statements.Add(
            new IfElse(
                new Variable("TestVar"),
                [new GotoAct(child1.ActId)],
                [new AssignVariable("Oops", true)])
            );

        var choice2 = CreateChoice("Child2");
        choice2.Statements.Add(new GotoAct(child2.ActId));
        
        root.Choices.Add(choice1);
        root.Choices.Add(choice2);
        story.Acts.Add(root);
        story.Acts.Add(child1);
        story.Acts.Add(child2);
        story.RootActId = root.ActId;
        _context.SaveChanges();
        
        var errors =  Analyse(story);
        
        Assert.Single(errors);
        Assert.Equal(ErrorType.MissingGotoActStatement, errors[0].ErrorType);
        Assert.Equal(root.ActId, errors[0].ActId);
    }
    
    [Fact]
    public void TestUnreachableStatementsInvalid()
    {
        var story =  CreateStory();
        var root = CreateAct("Root");
        var child = CreateAct("Child");
        var choice =  CreateChoice("Choice");
        
        choice.Statements.Add(new GotoAct(child.ActId));
        choice.Statements.Add(new AssignVariable("x", true));
        
        root.Choices.Add(choice);
        story.Acts.Add(root);
        story.Acts.Add(child);
        story.RootActId = root.ActId;
        _context.SaveChanges();
        
        var errors = Analyse(story);

        Assert.Single(errors);
        Assert.Equal(ErrorType.UnreachableStatements, errors[0].ErrorType);
        Assert.Equal([1], errors[0].Path ?? []);
    }
    
    [Fact]
    public void TestValidStory()
    {
        var story = CreateStory();
        var root = CreateAct("Root");
        var child1 =  CreateAct("Child1");
        var child2 = CreateAct("Child2");
        var child3 = CreateAct("Child3");
        var grandchild1 = CreateAct("Grandchild1");
        var end = CreateAct("End");
        
        var choice1 =  CreateChoice("Choice1");
        var choice2 = CreateChoice("Choice2");
        var choice3 = CreateChoice("Choice3");
        var fastForward = CreateChoice("FastForward");
        var gotoGrandChild = CreateChoice("GotoGrandChild");
        var tryToGetToEnd = CreateChoice("TryToGetToEnd");
        
        choice1.Statements.Add(new AssignVariable("Child1Visited", true));
        choice1.Statements.Add(new GotoAct(child1.ActId));
        choice2.Statements.Add(new GotoAct(child2.ActId));
        choice3.Statements.Add(new GotoAct(child3.ActId));
        fastForward.Statements.Add(new GotoAct(end.ActId));
        gotoGrandChild.Statements.Add(new GotoAct(grandchild1.ActId));
        tryToGetToEnd.Statements.Add(
            new IfElse(
                new Variable("Child1Visited"),
                [new GotoAct(end.ActId)],
                [new GotoAct(root.ActId)]));
        
        root.Choices.Add(choice1);
        root.Choices.Add(choice2);
        root.Choices.Add(choice3);
        root.Choices.Add(fastForward);
        child2.Choices.Add(gotoGrandChild);
        grandchild1.Choices.Add(tryToGetToEnd);
        
        story.Acts.Add(root);
        story.Acts.Add(child1);
        story.Acts.Add(child2);
        story.Acts.Add(child3);
        story.Acts.Add(grandchild1);
        story.Acts.Add(end);
        
        story.RootActId = root.ActId;
        _context.SaveChanges();
        
        var errors = Analyse(story);
        
        Assert.Empty(errors);
    }
    
    // Dispose runs once per test method
    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}