using StoryGameMVC.Models;

namespace StoryGameMVC.DAL;

public interface IStoryRepository
{
    Task<IEnumerable<Story>> GetAllStoriesAsync();
    Task<Story?> FindStoryAsync(int storyId);
    Task<Story?> FindStoryAsyncIncludeActs(int storyId);
    Task<StoryAct?> FindStoryActAsync(int storyActId);
    Task<StoryAct?> FindStoryActWithStoryAsync(int storyActId);
    Task AddStoryAsync(Story story);
    Task UpdateStoryAsync(Story story);
    Task DeleteStoryAsync(int storyId);
    Task<StoryAct> GetRootStoryActAsync(Story story);
    Task UpdateStoryActAsync(StoryAct storyAct);
    Task SetRootStoryActAsync(int storyId, int storyActId);
    Task<StoryAct> AddStoryActAndSetRootIfEmptyAsync(int storyId, StoryAct storyAct);
    Task DeleteStoryActAsync(int storyActId);
}