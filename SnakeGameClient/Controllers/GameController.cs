
using System.Text.Json;
using SnakeGameClient.Models;
using Networking;
using System.IO;
using System.Net.Sockets;
namespace SnakeGameClient.Controllers;

/// <summary>
/// Processes game information received from the server.
/// Updates the game world with snakes, walls, and powerups.
/// </summary>
public class GameController
{
    
    private NetworkConnection? _connection;

    /// <summary>
    /// Notifies the view when the game world changes.
    /// </summary>
    public event Action? WorldUpdated;

    /// <summary>
    /// Indicates whether the client is connected to the server.
    /// </summary>
    public bool IsConnected => _connection?.IsConnected == true;
    
    public GameWorld World { get; } = new();

    /// <summary>
    /// Clears the previous game data and initializes
    /// the world when a player connects to the server.
    /// </summary>
    /// <param name="playerId">The player's assigned ID.</param>
    /// <param name="worldSize">The size of the game world.</param>
    public void InitializeWorld(int playerId, int worldSize)
    {
        World.Snakes.Clear();
        World.Walls.Clear();
        World.Powerups.Clear();

        World.PlayerId = playerId;
        World.Size = worldSize;
    }
    
    /// <summary>
    /// Connects to the Snake server and sends the player's name.
    /// Reads the player's ID and world size before starting
    /// to receive game updates.
    /// </summary>
    /// <param name="host">The server address.</param>
    /// <param name="port">The server port.</param>
    /// <param name="playerName">The player's name.</param>
    public async Task ConnectAsync(
        string host, int port, string playerName)
    {
        if (_connection != null)
            throw new InvalidOperationException(
                "Already connected to the server.");

        if (string.IsNullOrWhiteSpace(playerName))
            throw new ArgumentException(
                "Player name cannot be empty.");

        NetworkConnection connection = new();

        try
        {
            var (playerId, worldSize) = await Task.Run(() =>
            {
                connection.Connect(host, port);

                connection.Send(playerName);

                string idMessage = connection.ReadLine();
                string sizeMessage = connection.ReadLine();

                if (!int.TryParse(idMessage, out int id) ||
                    !int.TryParse(sizeMessage, out int size))
                {
                    throw new InvalidDataException(
                        "Invalid server handshake.");
                }

                return (id, size);
            });

            InitializeWorld(playerId, worldSize);

            _connection = connection;

            WorldUpdated?.Invoke();

            _ = Task.Run(() => ReceiveUpdates(connection));
        }
        catch
        {
            connection.Disconnect();
            throw;
        }
    }
    
    
    /// <summary>
    /// Continuously reads JSON messages from the server
    /// and updates the game world until the connection ends.
    /// </summary>
    /// <param name="connection">The active server connection.</param>
    private void ReceiveUpdates(NetworkConnection connection)
    {
        try
        {
            while (connection.IsConnected)
            {
                string message = connection.ReadLine();

                if (string.IsNullOrEmpty(message))
                    break;

                ProcessMessage(message);

                WorldUpdated?.Invoke();
            }
        }
        catch (IOException)
        {
            // The connection was interrupted.
        }
        catch (SocketException)
        {
            // The server or network disconnected.
        }
        catch (ObjectDisposedException)
        {
            // The connection was closed.
        }
        finally
        {
            connection.Disconnect();

            if (ReferenceEquals(_connection, connection))
                _connection = null;

            WorldUpdated?.Invoke();
        }
    }
    
    
    /// <summary>
    /// Sends a movement direction to the Snake server.
    /// </summary>
    /// <param name="direction">
    /// The direction: up, down, left, right, or none.
    /// </param>
    public void SendDirection(string direction)
    {
        if (_connection == null || !_connection.IsConnected)
            return;

        if (direction != "up" &&
            direction != "down" &&
            direction != "left" &&
            direction != "right" &&
            direction != "none")
        {
            throw new ArgumentException(
                "Invalid movement direction.");
        }

        string message = JsonSerializer.Serialize(
            new { moving = direction });

        _connection.Send(message);
    }




    /// <summary>
    /// Processes a JSON message received from the server.
    /// Identifies the object type and updates the game world.
    /// </summary>
    /// <param name="jsonMessage">A complete JSON message.</param>
    public void ProcessMessage(string jsonMessage)
    {
        using JsonDocument document = JsonDocument.Parse(jsonMessage);
        JsonElement root = document.RootElement;

        if (root.TryGetProperty("snake", out _))
        {
            UpdateSnake(jsonMessage);
        }
        else if (root.TryGetProperty("wall", out _))
        {
            UpdateWall(jsonMessage);
        }
        else if (root.TryGetProperty("power", out _))
        {
            UpdatePowerup(jsonMessage);
        }
    }

    /// <summary>
    /// Updates a snake using the data received from the server.
    /// Removes the snake if its player has disconnected.
    /// </summary>
    /// <param name="jsonMessage">The snake's JSON message.</param>
    private void UpdateSnake(string jsonMessage)
    {
        Snake? snake = JsonSerializer.Deserialize<Snake>(jsonMessage);

        if (snake == null)
            return;

        if (snake.Disconnected)
            World.Snakes.TryRemove(snake.Id, out _);
        else
            World.Snakes[snake.Id] = snake;
    }

    /// <summary>
    /// Adds or updates a wall in the game world.
    /// </summary>
    /// <param name="jsonMessage">The wall's JSON message.</param>
    private void UpdateWall(string jsonMessage)
    {
        Wall? wall = JsonSerializer.Deserialize<Wall>(jsonMessage);

        if (wall != null)
            World.Walls[wall.Id] = wall;
    }

    /// <summary>
    /// Updates a powerup or removes it when collected.
    /// </summary>
    /// <param name="jsonMessage">The powerup's JSON message.</param>
    private void UpdatePowerup(string jsonMessage)
    {
        Powerup? powerup =
            JsonSerializer.Deserialize<Powerup>(jsonMessage);

        if (powerup == null)
            return;

        if (powerup.Died)
            World.Powerups.TryRemove(powerup.Id, out _);
        else
            World.Powerups[powerup.Id] = powerup;
    }
    
    
    /// <summary>
    /// Closes the connection to the Snake server.
    /// </summary>
    public void Disconnect()
    {
        _connection?.Disconnect();
        _connection = null;
    }

}
