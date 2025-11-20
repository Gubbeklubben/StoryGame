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
            .Include(s => s.Acts)
            .ToListAsync();
    }
    
    public async Task<Story?> FindStory(
        int storyId,
        bool includeActs = false,
        bool includeChoices = false)
    {
        if (!includeActs)
            return await context.Stories.FindAsync(storyId);
        
        if (!includeChoices)
            return await context.Stories
                .Include(story => story.Acts)
                .FirstOrDefaultAsync(story => story.StoryId == storyId);

        return await context.Stories
            .Include(story => story.Acts)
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

    public async Task AddAct(Act act)
    {
        ArgumentNullException.ThrowIfNull(act);
        context.Acts.Add(act);
        await context.SaveChangesAsync();
    }

    public async Task<Act?> FindAct(int actId, bool includeChoices = false)
    {
        if (!includeChoices)
            return await context.Acts.FindAsync(actId);
        
        return await context.Acts
            .Include(act => act.Choices)
            .FirstOrDefaultAsync(act => act.ActId == actId);
    }

    public async Task UpdateAct(Act act)
    {
        ArgumentNullException.ThrowIfNull(act);
        context.Acts.Update(act);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAct(Act act)
    {
        ArgumentNullException.ThrowIfNull(act);
        context.Acts.Remove(act);
        await context.SaveChangesAsync();
    }

    public async Task AddChoice(Choice choice)
    {
        ArgumentNullException.ThrowIfNull(choice);
        context.Choices.Add(choice);
        await context.SaveChangesAsync();
    }

    public async Task<Choice?> FindChoice(int choiceId, bool includeAct = false)
    {
        if (!includeAct)
            return await context.Choices.FindAsync(choiceId);

        return await context.Choices
            .Include(choice => choice.Act)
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