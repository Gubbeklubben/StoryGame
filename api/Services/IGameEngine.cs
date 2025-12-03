using api.Models;

namespace api.Services;

public interface IGameEngine
{
    void Execute(IEnumerable<Statement> statements, GameState gameState);
}