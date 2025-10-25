using StoryGameMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace StoryGameMVC.DAL;

// public class GameStateRepository(StoryDbContext context, ILogger<GameStateRepository> logger) : IGameStateRepository
// Removed logger to avoid unused parameter warning
public class GameStateRepository(StoryDbContext context) : IGameStateRepository
{

    public async Task AddGameStateAsync(GameState gameState)
    {
        await context.GameStates.AddAsync(gameState);
        await context.SaveChangesAsync();
    }

    public async Task<GameState?> GetGameStateAsync()
    {
        return await context.GameStates.FirstOrDefaultAsync(gs => gs.GameStateId > 0);
    }

    public async Task UpdateGameStateAsync(GameState gameState)
    {
        // EF Core does not automatically detect Dictionary modifications
        context.Entry(gameState).Property(gs => gs.Environment).IsModified = true;
        await context.SaveChangesAsync();
    }

    public async Task<GameState?> GetGameStateWithStoryActAsync()
    {
        return await context.GameStates
            .Include(gs => gs.CurrentAct)
            .ThenInclude(act => act.Choices)
            .FirstOrDefaultAsync(gs => gs.GameStateId > 0);
    }
}