using System.Collections.Concurrent;

namespace SnakeGameClient.Models;

/// <summary>
/// Represents the current state of the game world.
/// Stores the world size, player ID, snakes, walls,
/// and powerups received from the server.
/// </summary>
public class GameWorld
{
    public int Size { get; set; }

    public int PlayerId { get; set; } = -1;

    public ConcurrentDictionary<int, Snake> Snakes { get; } = new();

    public ConcurrentDictionary<int, Wall> Walls { get; } = new();

    public ConcurrentDictionary<int, Powerup> Powerups { get; } = new();
}