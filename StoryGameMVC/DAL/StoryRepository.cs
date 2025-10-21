using StoryGameMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace StoryGameMVC.DAL;

public class StoryRepository(StoryDbContext context) : IStoryRepository
{
    public async Task AddStoryAsync(Story story)
    {
        await context.Stories.AddAsync(story);
        await context.SaveChangesAsync();
    }
    
    public async Task UpdateStoryAsync(Story story)
    {
        context.Stories.Update(story);
        await context.SaveChangesAsync();
    }

    public async Task DeleteStoryAsync(int storyId)
    {
        var story = await context.Stories.FindAsync(storyId);
        if (story == null)
            return;
        
        context.Stories.Remove(story);
        await context.SaveChangesAsync();
    }
    
    public async Task<Story?> FindStoryAsync(int storyId)
    {
        return await context.Stories.FindAsync(storyId);
    }

    public async Task<Story?> FindStoryAsyncIncludeActs(int storyId)
    {
        return await context.Stories
            .Include(story => story.StoryActs)
            .FirstOrDefaultAsync(story => story.StoryId == storyId);
    }

    public async Task<StoryAct?> FindStoryActAsync(int storyActId)
    {
        return await context.StoryActs
            .Include(act => act.Choices)
            .FirstOrDefaultAsync(act => act.StoryActId == storyActId);
    }

    public async Task<StoryAct?> FindStoryActWithStoryAsync(int storyActId)
    {
        return await context.StoryActs
            .Include(act => act.Story)
            .Include(act => act.Choices)
            .FirstOrDefaultAsync(act => act.StoryActId == storyActId);
    }

    public async Task<IEnumerable<Story>> GetAllStoriesAsync()
    {
        return await context.Stories
            .Include(s => s.StoryActs)
            .ToListAsync();
    }

    public async Task<StoryAct> GetRootStoryActAsync(Story story)
    {
        return await context.Entry(story)
            .Collection(s => s.StoryActs)
            .Query()
            .Where(act => act.IsRoot)
            .FirstOrDefaultAsync() ?? throw new InvalidOperationException("Story has no root act");
    }

    public async Task UpdateStoryActAsync(StoryAct storyAct)
    {
        context.StoryActs.Update(storyAct);
        await context.SaveChangesAsync();
    }
}