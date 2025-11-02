using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.DAL;

public class StoryRepository(
    StoryDbContext context,
    ILogger<StoryRepository> logger) : IStoryRepository
{
    public async Task AddStory(Story story)
    {
        await context.Stories.AddAsync(story);
        await context.SaveChangesAsync();
    }
    
    public async Task<ICollection<Story>> GetAllStories()
    {
        return await context.Stories
            .Include(s => s.StoryActs)
            .ToListAsync();
    }
    
    public async Task<Story?> FindStory(int storyId, bool includeStoryActs = false)
    {
        if (!includeStoryActs)
            return await context.Stories.FindAsync(storyId);
        
        return await context.Stories
            .Include(story => story.StoryActs)
            .FirstOrDefaultAsync(story => story.StoryId == storyId);
    }

    public async Task UpdateStory(Story story)
    {
        context.Stories.Update(story);
        await context.SaveChangesAsync();
    }

    public async Task DeleteStory(Story story)
    {
        context.Stories.Remove(story);
        await context.SaveChangesAsync();
    }
    
    public async Task<StoryAct> GetRootStoryAct(Story story)
    {
        if (story.RootStoryActId == null)
            throw new InvalidOperationException("Story has no root act");

        var rootAct = await context.StoryActs
            .Include(act => act.Choices)
            .FirstOrDefaultAsync(act => act.StoryActId == story.RootStoryActId);
        return rootAct ?? throw new InvalidOperationException("Root act not found");
    }
    
    public async Task SetRootStoryAct(int storyId, int storyActId)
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
    
    public async Task<StoryAct> AddStoryActAndSetRootIfEmpty(int storyId, StoryAct storyAct)
    {
        // Begin a transaction so adding the act and (optionally) setting the root are atomic.
        await using var tx = await context.Database.BeginTransactionAsync();

        // Ensure the story exists and get its current root id.
        var story = await context.Stories.FirstOrDefaultAsync(s => s.StoryId == storyId);
        if (story == null)
            throw new InvalidOperationException("Story not found");

        // Associate the new act and persist it to generate the ID.
        storyAct.StoryId =  story.StoryId;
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

    public async Task<StoryAct?> FindStoryAct(int storyActId, bool includeChoices = false)
    {
        if (!includeChoices)
            return await context.StoryActs.FindAsync(storyActId);
        
        return await context.StoryActs
            .Include(act => act.Choices)
            .FirstOrDefaultAsync(act => act.StoryActId == storyActId);
    }

    public async Task UpdateStoryAct(StoryAct storyAct)
    {
        context.StoryActs.Update(storyAct);
        await context.SaveChangesAsync();
    }

    public async Task DeleteStoryAct(StoryAct storyAct)
    {
        // Load the parent story including its acts so we can adjust the root act if needed
        var story = await FindStory(storyAct.StoryId, includeStoryActs: true);

        // Use a transaction to make the removal and any root update atomic
        await using var tx = await context.Database.BeginTransactionAsync();

        // Something is very wrong if story is null here, should probably throw...
        if (story?.RootStoryActId == storyAct.StoryActId)
        {
            // Pick another act as the root if available, otherwise clear the root
            var replacement = story.StoryActs
                .FirstOrDefault(sa => sa.StoryActId != storyAct.StoryActId);
            
            story.RootStoryActId = replacement?.StoryActId;
            context.Stories.Update(story);
            
            logger.LogInformation(
                "Story {storyId} root act changed to {storyActId}",
                story.StoryId, story.RootStoryActId);
        }
        context.StoryActs.Remove(storyAct);
        await context.SaveChangesAsync();
        await tx.CommitAsync();
    }

    public async Task AddChoice(Choice choice)
    {
        context.Choices.Add(choice);
        await context.SaveChangesAsync();
    }

    public async Task<Choice?> FindChoice(int choiceId, bool includeStoryAct = false)
    {
        if (!includeStoryAct)
            return await context.Choices.FindAsync(choiceId);

        return await context.Choices
            .Include(choice => choice.StoryAct)
            .FirstOrDefaultAsync(choice => choice.ChoiceId == choiceId);
    }

    public async Task UpdateChoice(Choice choice)
    {
        context.Choices.Update(choice);
        await context.SaveChangesAsync();
    }

    public async Task DeleteChoice(Choice choice)
    {
        context.Choices.Remove(choice);
        await context.SaveChangesAsync();
    }
}