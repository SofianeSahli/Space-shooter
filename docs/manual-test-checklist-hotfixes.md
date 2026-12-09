# Manual test checklist: gameplay hotfixes

Tip: for frame-rate checks, run once with VSync on (60 FPS) and once with VSync off or a 144 Hz cap.
Note anything odd in the Godot Output panel (new errors or exceptions).

## Laser beam
- [ ] Equip the laser beam. A Hunter dies in roughly `its HP / DamagePerSecond` seconds, not much faster.
- [ ] Damage is the same at 60 FPS and at 144/uncapped FPS.
- [ ] The beam damages asteroids (they are `Area2D`).
- [ ] The beam is not stopped by pickups or event zones in front of it, and does not collide with your own ship.
- [ ] The beam still stops on solid bodies (enemies, walls).
- [ ] The impact effect hides when the beam is retracted or not firing.
- [ ] Beam against a shielded target: shield absorbs damage, then health drops (the beam no longer does 0 damage).

## Damage and shield
- [ ] Activate the shield ability: the shield disappears when its duration ends, even if it was never hit.
- [ ] Shield breaks when its HP is depleted and the break effect plays once.
- [ ] Small hits (1-2 damage) on an armored enemy are not inflated.

## Mines
- [ ] A mine explosion damages asteroids as well as enemies.
- [ ] Mines still do not explode instantly on the player who dropped them.

## Charged shot
- [ ] Tap fire: low damage, small and slow shot.
- [ ] Hold about half of the max charge time: medium damage and size.
- [ ] Hold the full time: maximum damage, speed and size.
- [ ] Hold much longer than the max: stays at maximum, not above it.

## Ammo
- [ ] Pick up ammo for the equipped weapon with a full magazine: shooting is not interrupted and no reload starts.
- [ ] Pick up ammo mid-reload: the reload does not restart.
- [ ] Empty the magazine with reserve at 0, pick up ammo: the weapon reloads and works again.
- [ ] Reserve ammo never exceeds the weapon's max reserve.
- [ ] Using an ammo item for a weapon that is not equipped keeps the item (it is not consumed).

## Skills and progression
- [ ] Level up once: skill points shows 1.
- [ ] Unlock one node: points drop to 0 and the node is unlocked.
- [ ] Try to unlock a second node with 0 points: it is refused.
- [ ] Unlock a cooldown/range modifier node: the ability changes by one step (not double).
- [ ] Prerequisite nodes are still required.

## Inventory and pickups
- [ ] Fill the inventory, then walk over a drop: it stays on the ground (disappears only after its timer).
- [ ] Free a slot and pick it up before the timer ends: it is added.
- [ ] Stacking an item you already have still works.
- [ ] Use a health item: health goes up and one item is consumed.
- [ ] A consumable that has no effect configured does not crash the game.

## Economy and stats
- [ ] A new run starts with 1000 cash (was 100,000,000): shop purchases still work and block when you cannot afford.
- [ ] Player max health is 100 at start (HUD health bar matches).

## Blink
- [ ] Spamming the blink key does not start overlapping blinks.
- [ ] Blinking toward a wall/enemy stops short and does not teleport you inside it.
- [ ] Blink still works normally in open space and respects cooldown.

## Enemies
- [ ] A killed enemy no longer blocks or collides with the player or shots during its death animation.
- [ ] Killing several enemies quickly: game speed always returns to normal (no stuck slow motion).
- [ ] A Dreadnought far from the player does not spawn minions. Approaching within its detection range starts spawning, up to MaxMinions.
- [ ] Enemies without an Animator node do not throw errors on load.
- [ ] Enemy shots that never reach the screen disappear after about 8 seconds (watch Remote > scene tree in debug).

## Asteroids and world
- [ ] Asteroid spin speed looks the same as before at 60 FPS and the same at 144 FPS.
- [ ] Asteroids that spawn with no camera do not throw errors on exit.
- [ ] Starting the world without a player present does not throw errors in `ChunkManager`.

## Regression sweep
- [ ] Start the game, play for 5 minutes, die, and retry: no errors in the Output panel.
- [ ] Open the inventory, skill tree and shop: UI loads and updates.

## Known and not changed in this PR
- Score is reset before the Game Over screen can show it.
- `WorldBounds` (+-5000) does not match the 8192-unit chunks.
- Inventory contents may persist between retries (shared scene resources).
- Raising max health does not heal the player.
