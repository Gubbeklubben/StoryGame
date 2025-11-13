using api.Models;

namespace api.DAL;

public interface IStoryRepository
{
    Task AddStory(Story story);
    Task<ICollection<Story>> GetAllStories();
    Task<Story?> FindStory(int storyId, bool includeStoryActs = false, bool includeChoices = false);
    Task UpdateStory(Story story);
    Task DeleteStory(Story story);
    Task AddStoryAct(StoryAct storyAct);
    Task<StoryAct?> FindStoryAct(int storyActId, bool includeChoices = false);
    Task UpdateStoryAct(StoryAct storyAct);
    Task DeleteStoryAct(StoryAct storyAct);
    Task AddChoice(Choice choice);
    Task<Choice?> FindChoice(int choiceId, bool includeStoryAct = false);
    Task UpdateChoice(Choice choice);
    Task DeleteChoice(Choice choice);
}