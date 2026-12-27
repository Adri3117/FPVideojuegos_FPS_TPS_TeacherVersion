# Step 12 – Ammo, Power-ups, Enemy Spawn Gate and Win Game

## Setup
Open the project and run **Tools > FPS TPS > Step 12 - Add Ammo, Power-ups, Spawn Gate and Win**.
It sets up `Level1` (it needs the Game Over panel of Step 10) and removes the robots placed by hand.

## 1. Ammo per weapon
Each `WeaponSO` has `maxAmmo` and `ammoPerPickup`. `PlayerAmmo` counts the bullets of each weapon type,
and `Weapon` only shoots if `TryUse` returns true. `AmmoDisplay` shows the count.

| Weapon | Max ammo | Per power-up |
|---|---|---|
| Pistol | 30 | 12 |
| Machine Gun | 100 | 40 |
| Sniper | 10 | 4 |

## 2. Power-ups
`PowerUpPickup` is the base class (trigger + respawn after 15 s). `AmmoPickup` (yellow box) refills the weapon
in the hand and `HealthPickup` (green cross) gives one life back. Neither goes over the max,
and they stay in the level if the player does not need them.

## 3. Enemy Spawn Gate
`EnemySpawnGate` creates 10 robots in total, one every 4 s, with at most 3 alive at the same time.
It listens to the new `EnemyHealth.Died` event to count the destroyed ones.

## 4. Win Game
`EnemyCounter` shows `ENEMIES x / 10`. At 10 it calls `PlayerHealth.EndGame` with the **YOU WIN** panel,
which has the same **Play Again** button as Game Over.
