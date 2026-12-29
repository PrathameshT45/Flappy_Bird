# 🐦 Flappy Bird Clone

A **2D Flappy Bird-inspired game** developed using **Unity** and **C#**.
The project recreates the core Flappy Bird gameplay experience,
featuring physics-based bird movement, obstacle spawning, score
tracking, collision detection, and game-state management.

------------------------------------------------------------------------

## 🚀 Features

-   🐤 **Bird Movement**
    -   Physics-based movement using Unity's `Rigidbody2D`.
    -   Flap using the **Space key** or **right mouse button**.
-   🚧 **Pipe Spawning**
    -   Spawns pipe obstacles at timed intervals.
    -   Randomizes vertical positions to create varied gameplay.
-   ↔️ **Pipe Movement**
    -   Moves obstacles across the screen.
    -   Uses `Time.deltaTime` for frame-rate-independent movement.
-   💥 **Collision & Boundary Detection**
    -   Detects collisions between the bird and obstacles.
    -   Triggers game over when the bird crosses the defined vertical
        boundaries.
-   🏆 **Score System**
    -   Increases the score when the bird passes through the pipe
        scoring area.
    -   Displays score updates through the Unity UI.
-   🎮 **Game State Management**
    -   Start screen with a Play button.
    -   Game-over screen when the player loses.
    -   Restart functionality to reload the current scene.

------------------------------------------------------------------------

# 🏗️ Project Architecture

``` text
                         User
                           │
                           ▼
                    Unity Game Scene
                           │
             ┌─────────────┴─────────────┐
             │                           │
        Player Input                 Game UI
       Space / Right Click        Start / Score /
             │                    Game Over / Restart
             ▼                           │
         BirdScript                       │
             │                           │
     Rigidbody2D Physics                 │
             │                           │
     Collision & Boundary                │
         Detection                       │
             │                           │
             └─────────────┬─────────────┘
                           │
                       LogicScript
                           │
                 ┌─────────┴─────────┐
                 │                   │
             Score System       Game State
                 │                   │
                 └─────────┬─────────┘
                           │
                     Pipe System
                           │
                ┌──────────┴──────────┐
                │                     │
          PipeSpawnScript       PipeMoveScript
                │                     │
         Randomized Spawning      Pipe Movement
                │                     │
                └──────────┬──────────┘
                           │
                      Pipe Obstacles
```

------------------------------------------------------------------------

# 📂 Project Structure

``` text
Flappy-Bird/
│
├── Assets/
│   ├── Scenes/
│   │   └── MainScene.unity
│   │
│   ├── Scripts/
│   │   ├── BirdScript.cs
│   │   ├── LogicScript.cs
│   │   ├── PipeMoveScript.cs
│   │   ├── PipeSpawnScript.cs
│   │   └── PipeMiddleScript.cs
│   │
│   ├── Prefabs/
│   │   └── Pipe Prefab
│   │
│   └── ...
│
├── Packages/
├── ProjectSettings/
└── README.md
```

> The folder and scene names above are an example layout. Adjust them to
> match the actual folders in your Unity project.

------------------------------------------------------------------------

# ⚙️ Technology Stack

  Category               Technologies
  ---------------------- --------------------------
  Game Engine            Unity
  Programming Language   C#
  Physics                Rigidbody2D, Collider2D
  User Interface         Unity UI
  Input Handling         Keyboard and Mouse Input
  Scene Management       Unity Scene Management
  Version Control        Git & GitHub

------------------------------------------------------------------------

# 🎮 Game Controls

  Action           Control
  ---------------- --------------------------------------------------
  Flap / Move Up   `Space`
  Flap / Move Up   Right Mouse Button
  Start Game       Click the Play button
  Restart Game     Click the restart button on the Game Over screen

------------------------------------------------------------------------

# 🧩 Main Scripts

  -----------------------------------------------------------------------
  Script                      Description
  --------------------------- -------------------------------------------
  `BirdScript.cs`             Handles bird input, flap movement, boundary
                              detection, and collision-based game-over
                              handling.

  `LogicScript.cs`            Manages game state, score updates, UI
                              screens, and restarting the current scene.

  `PipeMoveScript.cs`         Controls pipe movement using
                              `Time.deltaTime`.

  `PipeSpawnScript.cs`        Spawns pipe obstacles at timed intervals
                              with randomized vertical positions.

  `PipeMiddleScript.cs`       Detects when the bird passes through the
                              scoring area and updates the score.
  -----------------------------------------------------------------------

------------------------------------------------------------------------

# ⚙️ Core Gameplay Systems

### 1. Bird Movement

-   Uses `Rigidbody2D` to apply physics-based movement.
-   Sets upward velocity when the player presses Space or right-clicks.
-   Allows flap input only while the game is active and the bird is
    alive.

### 2. Pipe Spawning

-   Uses a timer to control pipe spawn intervals.
-   Randomizes the vertical spawn position to vary obstacle placement.
-   Starts spawning pipes after the player begins the game.

### 3. Pipe Movement

-   Moves pipe obstacles across the screen.
-   Uses `Time.deltaTime` to keep movement consistent across different
    frame rates.

### 4. Score Management

-   Uses a trigger collider in the pipe gap to detect when the bird
    passes through.
-   Calls the score update method to increase and display the player's
    score.

### 5. Game Over & Restart

-   Detects collisions and out-of-boundary movement.
-   Displays the Game Over screen.
-   Reloads the active scene when the player chooses to restart.

------------------------------------------------------------------------

# ▶️ How to Run the Project

## 1. Install Unity

Install **Unity Hub** and a Unity Editor version compatible with the
project.

## 2. Clone the repository

``` bash
git clone https://github.com/yourusername/flappy-bird.git

cd flappy-bird
```

## 3. Open the project

1.  Open Unity Hub.
2.  Select **Add** or **Add project from disk**.
3.  Choose the cloned project folder.
4.  Open the project in Unity.

## 4. Run the game

1.  Open the main game scene from the `Assets/Scenes` folder.
2.  Press the **Play** button in the Unity Editor.
3.  Click the in-game **Play** button to start.
4.  Use Space or the right mouse button to flap.

------------------------------------------------------------------------

# 📖 How It Works

1.  The game loads and displays the start screen.
2.  The player clicks the Play button to begin.
3.  The bird becomes active and pipe spawning starts.
4.  The player uses Space or right-click to control the bird's upward
    movement.
5.  Pipes move across the screen while the player avoids collisions.
6.  Passing through the pipe scoring area increases the score.
7.  A collision or boundary violation triggers the Game Over screen.
8.  The player can restart the game by reloading the current scene.

------------------------------------------------------------------------

# 🧠 Concepts Learned

-   Unity GameObjects and Components
-   C# scripting and object-oriented programming
-   `MonoBehaviour` lifecycle methods
-   2D physics using `Rigidbody2D`
-   Keyboard and mouse input handling
-   Collision and trigger detection
-   Prefabs and runtime object spawning
-   Randomized object positioning
-   `Time.deltaTime` for frame-rate-independent movement
-   UI management and score updates
-   Game-state handling
-   Scene reloading using `SceneManager`

------------------------------------------------------------------------

# 📸 Screenshots

Add screenshots of your game to a `screenshots/` folder and update the
image paths below.

``` text
screenshots/
├── start-screen.png
├── gameplay.png
└── game-over.png
```

Example:

``` markdown
![Start Screen](screenshots/start-screen.png)

![Gameplay](screenshots/gameplay.png)

![Game Over](screenshots/game-over.png)
```

------------------------------------------------------------------------

# 🎯 Future Enhancements

-   Implement **object pooling** to reduce repeated `Instantiate` and
    `Destroy` operations.
-   Add **difficulty scaling** by increasing pipe speed and adjusting
    spawn intervals.
-   Save the **high score** using `PlayerPrefs`.
-   Add sound effects and background music.
-   Improve separation between UI presentation and game logic.
-   Add mobile-friendly touch controls.

------------------------------------------------------------------------

# 👨‍💻 Author

**Prathamesh Tashildar**

Final Year B.E. -- Artificial Intelligence & Machine Learning

Interested in: - Unity Game Development - C# Programming - Game
Mechanics - Artificial Intelligence & Machine Learning - Software
Development

------------------------------------------------------------------------

# 📄 License

Add a license file if you intend to distribute this project under an
open-source license.
