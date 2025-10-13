using StoryGameMVC.Models;

namespace StoryGameMVC.Services;

public interface IGameEngine
{
    void FollowLink(Link link, GameState gameState);
}