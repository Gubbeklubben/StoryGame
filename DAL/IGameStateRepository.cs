using StoryGameMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace StoryGameMVC.DAL;

public interface IGameStateRepository
{
    Task AddGameStateAsync(GameState gameState);
    Task<GameState?> GetGameStateAsync();
    Task UpdateGameStateAsync(GameState gameState);
    Task<GameState?> GetGameStateWithStoryActAsync();
}