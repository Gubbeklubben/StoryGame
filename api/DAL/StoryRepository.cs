using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.DAL;

public class StoryRepository(StoryDbContext context, ILogger<StoryRepository> logger) : IStoryRepository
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

    public async Task SetRootStoryActAsync(int storyId, int storyActId)
    {
        var story = await context.Stories.FindAsync(storyId);
        if (story == null)
            throw new InvalidOperationException("Story not found");

        // Ensure the story act exists and belongs to the provided story.
        var act = await context.StoryActs.FindAsync(storyActId);
        if (act == null || act.StoryId != storyId)
            throw new InvalidOperationException("Story act not found or does not belong to the specified story");

        story.RootStoryActId = storyActId;
        context.Stories.Update(story);
        await context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Story>> GetAllStoriesAsync()
    {
        return await context.Stories
            .Include(s => s.StoryActs)
            .ToListAsync();
    }

    public async Task<StoryAct> GetRootStoryActAsync(Story story)
    {
        if (story.RootStoryActId == null)
            throw new InvalidOperationException("Story has no root act");

        var rootAct = await context.StoryActs
            .Include(act => act.Choices)
            .FirstOrDefaultAsync(act => act.StoryActId == story.RootStoryActId);
        return rootAct ?? throw new InvalidOperationException("Root act not found");
    }

    public async Task UpdateStoryActAsync(StoryAct storyAct)
    {
        context.StoryActs.Update(storyAct);
        await context.SaveChangesAsync();
    }

    public async Task<StoryAct> AddStoryActAndSetRootIfEmptyAsync(int storyId, StoryAct storyAct)
    {
        // Begin a transaction so adding the act and (optionally) setting the root are atomic.
        await using var tx = await context.Database.BeginTransactionAsync();

        // Ensure the story exists and get its current root id.
        var story = await context.Stories.FirstOrDefaultAsync(s => s.StoryId == storyId);
        if (story == null)
            throw new InvalidOperationException("Story not found");

        // Associate the new act and persist it to generate the ID.
        storyAct.StoryId = storyId;
        await context.StoryActs.AddAsync(storyAct);
        await context.SaveChangesAsync();

        // If the story had no root, set the newly created act as root and persist.
        if (story.RootStoryActId == null)
        {
            story.RootStoryActId = storyAct.StoryActId;
            context.Stories.Update(story);
            await context.SaveChangesAsync();
            logger.LogInformation("Story {storyId} root act set to {storyActId}", storyId, story.RootStoryActId);
        }

        await tx.CommitAsync();
        return storyAct;
    }

    public async Task DeleteStoryActAsync(int storyActId)
    {
        var storyAct = await context.StoryActs.FindAsync(storyActId);
        if (storyAct == null)
            return;

        // Load the parent story including its acts so we can adjust the root act if needed
        var story = await context.Stories
            .Include(s => s.StoryActs)
            .FirstOrDefaultAsync(s => s.StoryId == storyAct.StoryId);

        // Use a transaction to make the removal and any root update atomic
        await using var tx = await context.Database.BeginTransactionAsync();

        if (story != null && story.RootStoryActId == storyActId)
        {
            // Pick another act as the root if available, otherwise clear the root
            var replacement = story.StoryActs.FirstOrDefault(sa => sa.StoryActId != storyActId);
            story.RootStoryActId = replacement?.StoryActId;
            context.Stories.Update(story);
            logger.LogInformation("Story {storyId} root act changed to {storyActId}", story.StoryId, story.RootStoryActId);
        }

        context.StoryActs.Remove(storyAct);
        await context.SaveChangesAsync();
        await tx.CommitAsync();
    }
}