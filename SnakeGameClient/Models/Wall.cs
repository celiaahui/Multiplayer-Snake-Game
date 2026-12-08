using System.Text.Json.Serialization;

namespace SnakeGameClient.Models;
/// <summary>
/// Represents a wall in the game world.
/// Stores the wall's unique ID and the two endpoints
/// used to determine its position.
/// </summary>
public class Wall
{
    [JsonPropertyName("wall")]
    public int Id { get; set; }

    [JsonPropertyName("p1")]
    public GamePoint Start { get; set; } = new();

    [JsonPropertyName("p2")]
    public GamePoint End { get; set; } = new();
}