using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.DAL;

public class GameStateRepository(StoryDbContext context) : IGameStateRepository
{
    public async Task<GameState?> FindByUserId(string userId, bool includeAct = false)
    {
        if (!includeAct)
            return await context.GameStates.FirstOrDefaultAsync(
                gs => gs.UserId == userId);
        
        return await context.GameStates
            .Include(gs => gs.CurrentAct)
            .ThenInclude(act => act.Choices)
            .FirstOrDefaultAsync(gs => gs.UserId == userId);
    }
    
    public async Task AddGameState(GameState gameState)
    {
        await context.GameStates.AddAsync(gameState);
        await context.SaveChangesAsync();
    }

    public async Task UpdateGameState(GameState gameState)
    {
        context.GameStates.Update(gameState);
        await context.SaveChangesAsync();
        /* Explicit reloads necessary because after switching to API
         * GameController no longer redirects after executing a choice.
         */
        await context.Entry(gameState).Reference(gs => gs.CurrentAct).LoadAsync();
        await context.Entry(gameState.CurrentAct).Collection(act => act.Choices).LoadAsync();
    }
}