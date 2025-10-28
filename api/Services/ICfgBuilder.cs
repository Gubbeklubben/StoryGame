using StoryGameMVC.Models;
using StoryGameMVC.Models.Validation;

namespace StoryGameMVC.Services;

public interface ICfgBuilder<T>
{
    DirectedGraph<T> BuildForChoice(IEnumerable<Statement> statements);
    DirectedGraph<T> BuildForStory(StoryAct rootStoryAct);
}