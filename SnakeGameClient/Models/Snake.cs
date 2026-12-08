using System.Text.Json.Serialization;

namespace SnakeGameClient.Models;
/// <summary>
/// Represents a snake in the game.
/// Stores its ID, name, body, direction, score, and current state.
/// The snake's information is updated using data received from the server.
/// </summary>
public class Snake
{
    [JsonPropertyName("snake")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("body")]
    public List<GamePoint> Body { get; set; } = new();

    [JsonPropertyName("dir")]
    public GamePoint Direction { get; set; } = new();

    [JsonPropertyName("score")]
    public int Score { get; set; }

    [JsonPropertyName("died")]
    public bool Died { get; set; }

    [JsonPropertyName("alive")]
    public bool Alive { get; set; }

    [JsonPropertyName("dc")]
    public bool Disconnected { get; set; }

    [JsonPropertyName("join")]
    public bool Joined { get; set; }
}