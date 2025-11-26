using api.Models;

namespace api.DAL;

public interface IGameStateRepository
{
    Task<GameState?> FindByUserId(string userId, bool includeAct = false);
    Task AddGameState(GameState gameState);
    Task UpdateGameState(GameState gameState);
}