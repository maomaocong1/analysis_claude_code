# Unity Example Project

A minimal 2D platformer example built with Unity 2022.3 LTS demonstrating clean C# patterns.

## Unity Version

**2022.3.20f1 (LTS)**

## Project Structure

```
Assets/
  Scripts/
    Player/
      PlayerController.cs   - Rigidbody2D movement + jumping
      PlayerHealth.cs       - Health/damage with UnityEvents
    Enemy/
      EnemyController.cs    - Patrol / Chase / Attack FSM
    Managers/
      GameManager.cs        - Singleton, score, lives, scene reload
      AudioManager.cs       - Centralised sound playback
    UI/
      HUDController.cs      - Score, lives, health bar, game-over panel
```

## Getting Started

1. Open the project in Unity 2022.3+
2. Open `Assets/Scenes/MainScene.unity`
3. Press **Play**

## Scene Setup

### Player GameObject
- Add `PlayerController` and `PlayerHealth` components
- Tag it **Player**
- Add a child `GroundCheck` Transform positioned just below the feet
- Set the `Ground` layer on your tilemap colliders

### Enemy GameObject
- Add `EnemyController`
- Ensure the scene contains a GameObject tagged **Player**

### Managers
- Create an empty GameObject named **GameManager** and attach `GameManager`
- Create an empty GameObject named **AudioManager** and attach `AudioManager`; assign clips in the Inspector

### HUD Canvas
- Create a Canvas and attach `HUDController`
- Wire up the UI references (TextMeshPro labels, Slider, restart Button)
- Connect `PlayerHealth.OnHealthChanged` → `HUDController.UpdateHealth`
- Connect `PlayerHealth.OnDeath` → `GameManager.LoseLife`

## Key Patterns

| Pattern | Where |
|---|---|
| Singleton | `GameManager`, `AudioManager` |
| State Machine | `EnemyController` (Patrol/Chase/Attack) |
| UnityEvents | `PlayerHealth` – decoupled damage/death wiring |
| RequireComponent | `PlayerController`, `EnemyController` |
