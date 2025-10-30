using api.Models;

namespace api.DAL;

public interface IGameStateRepository
{
    Task AddGameStateAsync(GameState gameState);
    Task<GameState?> GetGameStateAsync();
    Task UpdateGameStateAsync(GameState gameState);
    Task<GameState?> GetGameStateWithStoryActAsync();
}