using StoryGameMVC.Models;

namespace StoryGameMVC.Services;

public interface IStoryValidator
{
    StoryValidationReport Validate(Story story);
}