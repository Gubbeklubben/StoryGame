using api.Models;
using api.Models.Validation;

namespace api.Services;

public interface ICfgBuilder<T>
{
    DirectedGraph<T> BuildForStatements(IEnumerable<Statement> statements);
    DirectedGraph<T> BuildForStory(StoryAct rootStoryAct);
}