using api.DAL;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Tests;

public sealed class StoryRepositoryTests : IDisposable
{
    private readonly StoryDbContext _context;

    // Constructor runs once per test method
    public StoryRepositoryTests()
    {
        var builder = new DbContextOptionsBuilder<StoryDbContext>();
        builder.UseInMemoryDatabase(Guid.NewGuid().ToString());
        _context = new StoryDbContext(builder.Options);
        _context.Database.EnsureCreated();
    }

    [Fact]
    public async Task TestCreateStory()
    {
        var repo = new StoryRepository(_context);
        var story = new Story { Title = "TestStory" };
        
        await repo.AddStory(story);
        
        Assert.NotEqual(0, story.StoryId);
        Assert.Single(_context.Stories);
    }
    
    [Fact]
    public async Task TestFindStory()
    {
        var repo = new StoryRepository(_context);
        var story = new Story { Title = "TestStory" };
        
        await repo.AddStory(story);
        var retrievedStory = await repo.FindStory(story.StoryId);
        
        Assert.NotNull(retrievedStory);
        Assert.Equal(story.StoryId, retrievedStory.StoryId);
        Assert.Equal(story.Title, retrievedStory.Title);
    }


    [Fact]
    public async Task TestUpdateStory()
    {
        var repo = new StoryRepository(_context);
        var story = new Story { Title = "TestStory" };

        await repo.AddStory(story);
        const string newTitle = "NewTitle";
        story.Title = newTitle;
        await repo.UpdateStory(story);
        
        var retrievedStory = await repo.FindStory(story.StoryId);
        Assert.NotNull(retrievedStory?.Title);
        Assert.Equal(newTitle, retrievedStory.Title);
    }


    [Fact]
    public async Task TestDeleteStory()
    {
        var repo = new StoryRepository(_context);
        var story = new Story { Title = "TestStory" };
        
        await repo.AddStory(story);
        await repo.DeleteStory(story);
        
        Assert.Empty(_context.Stories);
    }

    // Dispose runs once per test method
    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}