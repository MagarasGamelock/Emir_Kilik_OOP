# Potion Arena

Potion Arena is a small 3D Unity game. The player moves a cube around an arena with the keyboard (WASD / arrow keys). Spike traps reduce the player's health and health potions restore it; when health reaches 0 the game is over.

## Roles

- **Main character** = `PlayerController` (the cube the player moves with the keyboard)
- **Protected value** = `Health` (property with a guard: never below 0, never above max health; `IsAlive` is a calculated property)
- **Decreases it** = `Trap` (spike trap, calls `TakeDamage`)
- **Increases it** = `HealthPotion` (pickup, calls `Heal`)
- **Base class** = `Pickup` (Trap and HealthPotion inherit from it and override `Apply`)
- **Data class** = `PlayerStats(playerName, maxHealth, moveSpeed)` (created with `new` in `PlayerController.Start()`)

## Controls

- WASD or arrow keys: move
