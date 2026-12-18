# Hold Your Ground

A Unity 6 (URP 2D) game in three phases:

1. **Menu** — outfit the drill ship: buy items from faction shops, pick a planet.
2. **Mining** — drive the drill ship down through procedurally generated rock, steering into ore veins.
3. **Battle** — the ship crashes into a cave. Command your crew RTS-style: build defenses, repair the ship, hold off the monsters until it's fixed.

## Opening the project

- Unity **6000.7 LTS** (exact version in `ProjectSettings/ProjectVersion.txt`). Unity Hub will offer to install it.
- Everything the project needs is in `Packages/manifest.json`; no extra downloads.
- Scenes to press Play in: `Assets/_Game/Scenes/MainMenu.unity` is the front door; `Mining` and `Battle` also run standalone with default run state.

## Layout

```
Assets/
  _Game/            everything we own
    Scripts/        one assembly per folder — see CLAUDE.md for the rules
    Prefabs/        grouped by phase
    Scenes/
    Art/
    Settings/       URP, input actions
    Tests/EditMode/ NUnit tests (Window > General > Test Runner)
  Resources/Content/  the game's JSON — this is the modding surface
  Resources/Tile/     tile assets referenced by path from resource JSON
  ThirdParty/       asset packs, FastNoiseLite, TextMesh Pro — never edited
tools/compile-check.ps1   headless compile (+ tests with -RunTests); Unity must not have the project open
```

`CLAUDE.md` holds the coding conventions and the architecture rules (layering, MonoBehaviour vs plain class, JSON contract).

## Modding

All content is JSON under `Assets/Resources/Content/<Type>/`. Each file is a JSON **array** of definitions, and every definition has a stable snake_case `id` that other definitions reference.

| Folder      | What it defines                                                          |
|-------------|--------------------------------------------------------------------------|
| `Resources` | base rock and ores: display name, toughness, which tiles they use        |
| `Planets`   | seed, base rock, ore spawn weights, noise settings, battle depths        |
| `Factions`  | shop factions and their research trees                                   |
| `Items`     | buyable items: cost, inventory size, faction, research, behaviours       |
| `Enemies`   | enemy stats and which prefab key they spawn as                           |
| `Battles`   | cave generation, spawn-area shape, enemy waves                           |
| `Settings`  | a single object: ship stats, mining streaming, miner stats, battle camera |

To override or add content without touching the shipped files, drop JSON into
`StreamingAssets/Mods/<your-mod>/<Type>/*.json` — same shapes, same folder names. Entries with an
existing `id` replace the shipped one; new ids are added. Mods load in folder-name order.

Every cross-reference (`item.faction`, `planet.ores[].resource`, `battle.waves[].enemy`, …) is validated at
startup. A bad reference logs the file, the id, and the key, then stops the game from starting — you will
never get a silent `KeyNotFoundException` mid-play.

The C# shapes live in `Assets/_Game/Scripts/Content/Defs/` (`*Def.cs`); property defaults there are the
defaults for omitted JSON keys. Enums are written as their names (`"noiseType": "OpenSimplex2"`).

The shipped JSON is generated from code so it can never drift from the Defs: **Hold Your Ground > Content >
Generate All Sample Content** in the editor menu rewrites it.

## Verifying a change

- In the editor: **Window > General > Test Runner > EditMode > Run All**. The content tests load every JSON
  file and fail on any broken reference or shape.
- From a shell with the editor closed:

  ```powershell
  .\tools\compile-check.ps1 -RunTests
  ```
