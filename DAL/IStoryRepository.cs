using StoryGameMVC.Models;

namespace StoryGameMVC.DAL;

public interface IStoryRepository
{
    Task<IEnumerable<Story>> GetAllStoriesAsync();
    Task<Story?> FindAsync(int storyId);
    Task AddStoryAsync(Story story);
    Task UpdateStoryAsync(Story story);
    Task DeleteStoryAsync(int id);
    Task<StoryAct> GetRootStoryActAsync(Story story);
    
}