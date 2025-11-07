using api.Models;

namespace api.DAL;

public interface IGameStateRepository
{
    Task<GameState?> FindByAuthUserId(string authUserId, bool includeStoryAct = false);
    Task AddGameState(GameState gameState);
    Task UpdateGameState(GameState gameState);
}