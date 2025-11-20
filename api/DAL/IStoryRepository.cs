using api.Models;

namespace api.DAL;

public interface IStoryRepository
{
    Task AddStory(Story story);
    Task<ICollection<Story>> GetAllStories();
    Task<Story?> FindStory(int storyId, bool includeActs = false, bool includeChoices = false);
    Task UpdateStory(Story story);
    Task DeleteStory(Story story);
    Task AddAct(Act act);
    Task<Act?> FindAct(int actId, bool includeChoices = false);
    Task UpdateAct(Act act);
    Task DeleteAct(Act act);
    Task AddChoice(Choice choice);
    Task<Choice?> FindChoice(int choiceId, bool includeAct = false);
    Task UpdateChoice(Choice choice);
    Task DeleteChoice(Choice choice);
}