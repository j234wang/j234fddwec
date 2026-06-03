# j234fddwec

## Minimal Playable Prototype

This repository is starting with the first core game system: `CharacterStats`.

The goal is to build the game in small playable layers instead of writing the full world, story, gacha system, board-game rules, and combat rules all at once.

## Current Core Module

### `CharacterStats`

Located at `src/GameCore/CharacterStats.cs`, this class gives each character a numerical backbone:

- character name
- maximum HP
- current HP
- attack
- defense
- speed
- energy
- damage handling
- healing
- death checks
- revival
- full restoration

## Suggested Next Build Order

1. `CharacterStats` — health, attack, defense, speed, energy, death state
2. `PlayerController` — movement, jumping, dashing
3. `CombatSystem` — basic attacks, skills, hit resolution
4. `EnemyAI` — patrol, chase, attack
5. `InteractSystem` — items, doors, dialogue, investigation
6. `SaveSystem` — save and load state
7. `UIManager` — health bars, cooldowns, quest prompts

## Design Principle

First make the character live. Then make the world judge them.
