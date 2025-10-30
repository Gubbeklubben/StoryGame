using api.Models;

namespace api.Services;

public interface IGameEngine
{
    void ExecuteChoice(Choice choice, GameState gameState);
}