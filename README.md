
# 🐍 Multiplayer Snake Game

A real-time multiplayer Snake game client built with **C#, .NET 10, and Blazor**.

This project combines TCP networking, asynchronous programming, real-time game-state updates, and interactive web development.

## 🎮 Features

- **Real-Time Multiplayer:** Connect to a Snake game server and compete with other players.
- **Interactive Controls:** Move your snake using WASD or arrow keys.
- **Dynamic Camera:** Automatically follows the player's snake.
- **Adjustable Zoom:** Zoom in and out using a slider, buttons, or the mouse wheel.
- **Live Leaderboard:** Track player scores and rankings.
- **Player Statistics:** View your score, status, and active game information.
- **Game Lobby:** Start or end a game session directly from the interface.
- **Responsive Interface:** Custom styling with CSS and SVG graphics.

## 🛠️ Tech Stack

| Technology | Purpose |
|------------|---------|
| C# | Application logic |
| .NET 10 | Application framework |
| Blazor Server | Interactive web interface |
| TCP/IP | Client-server communication |
| JSON | Game-state serialization |
| SVG | Real-time game rendering |
| CSS | User interface styling |
| Git & GitHub | Version control |

## 🏗️ Architecture

The application separates responsibilities into three main components:

### Models
Represent the game data, including snakes, walls, powerups, and the game world.

### Controller
Manages TCP connections, processes incoming JSON messages, maintains game state, and sends movement commands.

### View
Uses Blazor components to render the game world, display player statistics, and process user interactions.

## 📁 Project Structure

```text
Multiplayer-Snake-Game/
├── SnakeGameClient/
│   ├── Components/
│   │   └── Pages/
│   │       ├── Home.razor
│   │       └── Home.razor.css
│   ├── Controllers/
│   │   └── GameController.cs
│   ├── Models/
│   │   ├── GamePoint.cs
│   │   ├── GameWorld.cs
│   │   ├── Snake.cs
│   │   ├── Wall.cs
│   │   └── Powerup.cs
│   └── SnakeGameClient.csproj
├── Networking/
│   └── Networking.csproj
└── MultiplayerSnakeGame.slnx
```

## 🚀 Getting Started

### Prerequisites

- .NET 10 SDK
- JetBrains Rider, Visual Studio, or another C# editor
- A compatible multiplayer Snake server

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/celiaahui/Multiplayer-Snake-Game.git
```

**2. Navigate to the project**

```bash
cd Multiplayer-Snake-Game
```

**3. Build the application**

```bash
dotnet build
```

**4. Run the client**

```bash
dotnet run --project SnakeGameClient
```

**5. Connect to a compatible Snake server**

Start a compatible server separately, then enter its hostname and port in the application's welcome screen.

The client defaults to `localhost` on port `11000`.

**Note:** The external game server is not included in this repository.

## 🎯 Controls

| Key | Action |
|-----|--------|
| W / ↑ | Move Up |
| S / ↓ | Move Down |
| A / ← | Move Left |
| D / → | Move Right |
| Mouse Wheel | Zoom In / Out |
| Zoom Slider | Adjust Camera Zoom |
| Start Game | Connect to Server |
| End Game | Disconnect |

## 📸 Screenshots

Screenshots of the game lobby and live gameplay will be added here.

## 🧠 Technical Highlights

- Asynchronous TCP communication with a multiplayer server.
- JSON parsing and synchronization of live game objects.
- Concurrent collections for managing shared game state.
- Interactive SVG rendering inside Blazor.
- Event-driven keyboard and mouse controls.
- Camera tracking and adjustable zoom.
- Separation of game data, networking logic, and presentation.

## 🔮 Future Improvements

- Improved game animations and visual effects.
- Enhanced leaderboard and player profiles.
- More camera customization.
- Additional gameplay statistics.
- Automated testing and performance optimization.

## 👩🏽‍💻 Author

**Celia Ahui**

Computer Science & Mathematics Student

[GitHub](https://github.com/celiaahui)

