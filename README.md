# Emir_Kilik_OOP

Weekly OOP homeworks and the final project.

## Final project: Potion Arena (folder `PotionArena/`)

Potion Arena is a small 3D Unity game. The player moves a cube around an arena with the keyboard (WASD / arrow keys). Spike traps reduce the player's health and health potions restore it; when health reaches 0 the game is over.

- **Main character** = `PlayerController` (the cube the player moves with the keyboard)
- **Protected value** = `Health` (property with a guard: never below 0, never above max health; `IsAlive` is a calculated property)
- **Decreases it** = `Trap` (spike trap, calls `TakeDamage`)
- **Increases it** = `HealthPotion` (pickup, calls `Heal`)

### Step 2: inheritance

- **Base class** = `Pickup : MonoBehaviour` (everything that touches the player). The touch code (`OnTriggerEnter`, `GetComponent`, `Destroy`) is written only here.
- **Virtual method** = `protected virtual void Apply(PlayerController player)`
- **Protected fields** = `amount`, `destroyOnTouch` (used by the children)
- **Child classes** = `Trap : Pickup` (overrides `Apply` to call `TakeDamage`) and `HealthPotion : Pickup` (overrides `Apply`, calls `base.Apply(player)` and then `Heal`)
- **Data class** = `PlayerStats(playerName, maxHealth, moveSpeed)` (created with `new` in `PlayerController.Start()`)

Scripts: `PotionArena/Assets/Scripts/` — Unity 6.6, open the `PotionArena` folder in Unity Hub and play `Assets/Scenes/SampleScene`.
