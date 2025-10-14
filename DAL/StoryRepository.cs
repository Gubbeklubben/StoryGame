using StoryGameMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace StoryGameMVC.DAL;

public class StoryRepository(StoryDbContext context) : IStoryRepository
{

    public Task AddStoryAsync(Story story)
    {
        throw new NotImplementedException();
    }

    public Task DeleteStoryAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<Story>> GetAllStoriesAsync()
    {
        return await context.Stories
            .Include(s => s.StoryActs)
            .ToListAsync();
    }

    public async Task<Story?> FindAsync(int storyId)
    {
        return await context.Stories.FindAsync(storyId);
    }


    public Task UpdateStoryAsync(Story story)
    {
        throw new NotImplementedException();
    }

    public async Task<StoryAct> GetRootStoryActAsync(Story story)
    {
        return await context.Entry(story)
            .Collection(s => s.StoryActs)
            .Query()
            .Where(act => act.IsRoot)
            .FirstOrDefaultAsync() ?? throw new InvalidOperationException("Story has no root act");
    }

}