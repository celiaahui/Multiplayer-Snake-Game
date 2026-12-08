using System.Text.Json.Serialization;

namespace SnakeGameClient.Models;
/// <summary>
/// Represents a powerup that snakes can collect.
/// Stores its ID, position, and whether it has been removed.
/// </summary>
public class Powerup
{
    [JsonPropertyName("power")]
    public int Id { get; set; }

    [JsonPropertyName("loc")]
    public GamePoint Position { get; set; } = new();

    [JsonPropertyName("died")]
    public bool Died { get; set; }
}