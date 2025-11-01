using api.DTO;
using api.Models;

namespace api.DAL;

public interface IStoryRepository
{
    Task AddStory(Story story);
    Task<ICollection<Story>> GetAllStories();
    Task<Story?> FindStory(int storyId, bool includeStoryActs = false);
    Task UpdateStory(Story story);
    Task DeleteStory(Story story);
    Task<StoryAct> GetRootStoryAct(Story story);
    Task SetRootStoryAct(int storyId, int storyActId);
    Task<StoryAct> AddStoryActAndSetRootIfEmpty(int storyId, StoryAct storyAct);
    Task<StoryAct?> FindStoryAct(int storyActId, bool includeChoices = false);
    Task UpdateStoryAct(StoryAct storyAct);
    Task DeleteStoryAct(StoryAct storyAct);
    Task AddChoice(Choice choice);
    Task<Choice?> FindChoice(int choiceId, bool includeStoryAct = false);
    Task UpdateChoice(Choice choice);
    Task DeleteChoice(Choice choice);
}