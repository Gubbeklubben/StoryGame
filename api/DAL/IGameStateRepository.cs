using api.Models;

namespace api.DAL;

public interface IGameStateRepository
{
    Task<GameState?> GetGameState(bool includeStoryAct = false);
    Task AddGameState(GameState gameState);
    Task UpdateGameState(GameState gameState);
}