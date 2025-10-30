using StoryGameMVC.Models;

namespace StoryGameMVC.Services;

public interface IGameEngine
{
    void ExecuteChoice(Choice choice, GameState gameState);
}