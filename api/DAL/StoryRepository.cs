using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.DAL;

public class StoryRepository(StoryDbContext context) : IStoryRepository
{
    public async Task AddStory(Story story)
    {
        ArgumentNullException.ThrowIfNull(story);
        await context.Stories.AddAsync(story);
        await context.SaveChangesAsync();
    }
    
    public async Task<ICollection<Story>> GetAllStories()
    {
        return await context.Stories
            .Include(s => s.StoryActs)
            .ToListAsync();
    }
    
    public async Task<Story?> FindStory(
        int storyId,
        bool includeStoryActs = false,
        bool includeChoices = false)
    {
        if (!includeStoryActs)
            return await context.Stories.FindAsync(storyId);
        
        if (!includeChoices)
            return await context.Stories
                .Include(story => story.StoryActs)
                .FirstOrDefaultAsync(story => story.StoryId == storyId);

        return await context.Stories
            .Include(story => story.StoryActs)
            .ThenInclude(act => act.Choices)
            .AsSingleQuery()
            .FirstOrDefaultAsync(story => story.StoryId == storyId);
    }

    public async Task UpdateStory(Story story)
    {
        ArgumentNullException.ThrowIfNull(story);
        context.Stories.Update(story);
        await context.SaveChangesAsync();
    }

    public async Task DeleteStory(Story story)
    {
        ArgumentNullException.ThrowIfNull(story);
        context.Stories.Remove(story);
        await context.SaveChangesAsync();
    }

    public async Task AddStoryAct(StoryAct storyAct)
    {
        ArgumentNullException.ThrowIfNull(storyAct);
        context.StoryActs.Add(storyAct);
        await context.SaveChangesAsync();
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
        ArgumentNullException.ThrowIfNull(storyAct);
        context.StoryActs.Update(storyAct);
        await context.SaveChangesAsync();
    }

    public async Task DeleteStoryAct(StoryAct storyAct)
    {
        ArgumentNullException.ThrowIfNull(storyAct);
        context.StoryActs.Remove(storyAct);
        await context.SaveChangesAsync();
    }

    public async Task AddChoice(Choice choice)
    {
        ArgumentNullException.ThrowIfNull(choice);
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
        ArgumentNullException.ThrowIfNull(choice);
        context.Choices.Update(choice);
        await context.SaveChangesAsync();
    }

    public async Task DeleteChoice(Choice choice)
    {
        ArgumentNullException.ThrowIfNull(choice);
        context.Choices.Remove(choice);
        await context.SaveChangesAsync();
    }
}