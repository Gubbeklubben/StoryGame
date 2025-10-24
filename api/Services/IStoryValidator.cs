using StoryGameMVC.Models;
using StoryGameMVC.Models.Validation;

namespace StoryGameMVC.Services;

public interface IStoryValidator
{
    StoryValidationReport Validate(Story story);
}