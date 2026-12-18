# Core Systems — Build Status

What the design in [GameDesign.md](GameDesign.md) needs, and what the code has as of 2026-12-17.

✅ done · 🟡 partly there · ❌ not started

## Foundation
| System | Status | What exists | What's missing |
|---|---|---|---|
| Content loading (JSON, mods, validation) | ✅ | `ContentDatabase` loads `Resources/Content` then `StreamingAssets/Mods`, overrides by id, checks cross-references | Defs for everything new below |
| Content generators | ✅ | `Editor/ContentGenerators` write the shipped JSON | — |
| Scene flow | ✅ | `SceneFlow` + `GameScene` enum; scenes built by `SceneControllerBase.Build` with an editor preview | — |
| Run state between scenes | 🟡 | `RunState`: planet, ship stats, loadout list, mined resources, battle index, depth | Loadout is never filled; nothing resets it between runs |
| Save / playthrough state | ❌ | — | Save file for money, ores, research, chosen upgrade paths, cores, planets reached; New Game+ |
| Input | ✅ | New Input System; one reader per phase (`DrillInput`, `BattleInput`) | Pause action not wired into any scene |
| Tests | 🟡 | 11 EditMode tests, 70 cases (content, generation, caves walkable) | Nothing for economy, run end or items yet |

## Hub
| System | Status | What exists | What's missing |
|---|---|---|---|
| Main menu, options | ✅ | Play, Options (resolution, quality, fullscreen, volume), Quit | — |
| Ship screen rooms | 🟡 | Launch, Shop & Cargo, Choose Planet | Drill ship bay, research bays, sonar, engines, coms bay; hover tint |
| Planet select | 🟡 | Carousel; confirm sets `RunState.SelectedPlanet` | Only 1 planet in content; locked planets; engine/core requirement |
| Cargo grid packing | ✅ | `InventoryGrid` + `DraggableItem`: drag, place, move, keep between visits | — |
| Shop (buy with money) | 🟡 | Lists the first faction's items | Prices, money, faction tabs; buying is free (`TryBuy` stub) |
| Sell back unused items | ❌ | Dragging out of cargo destroys the item | Refund at the sell-back ratio |
| Packed cargo becomes the loadout | ❌ | — | Cargo → `RunState.Loadout` on launch |
| Research (unlock with ores) | ❌ | `ResearchDef` and faction research lists exist in JSON | Research screen, unlock state, ore costs |
| Drill ship upgrades (Miners Guild) | ❌ | `ShipDef` base stats | Tiers for speed, fuel, sharpness, inventory, hull, turn radius |
| Upgrade paths (locked per playthrough) | ❌ | — | Path data, choice, lock, saved |
| Sonar (scan for an ore) | ❌ | — | Ore choice → richer region for the run |
| Economy: money and ore wallet | ❌ | `MinedResources` for the current run only | Persistent money and ores, selling ore, money-only ores |
| Factions (Guild, Dwarves, Elves, Lattice) | 🟡 | Faction loading, research lists | Content is still placeholder (Engineers, Military) |
| Coms bay story | ❌ | — | Contacts, assistant, chat UI |
| Onboarding (skippable) | ❌ | — | — |

## Mining
| System | Status | What exists | What's missing |
|---|---|---|---|
| World generation and streaming | ✅ | Noise planet, chunks generated in parallel, unloading | Per-planet tile sets, soft rock, bedrock |
| Drill movement and steering | ✅ | Constant descent, turn limit and speed from `ShipDef` | W/S speed control (Speed upgrade), throttle |
| Mining tiles, collecting ore | ✅ | `TileMiner` clears tiles under the drill and adds resources | Ore toughness / sharpness effect |
| Fuel | 🟡 | Stat and HUD bar | Doesn't drain; running out doesn't end the run |
| Sharpness | 🟡 | Stat and HUD bar | Doesn't drain; no effect on speed |
| Drill ship hull / HP | ❌ | — | HP, damage, breaking |
| Hazards and harmful resources | ❌ | — | — |
| Leeches | ❌ | — | Enemy that attaches while mining |
| Sound cannon (mining mode) | ❌ | — | Aiming, firing, hitting leeches |
| Mining items (missiles, satchel, …) | 🟡 | HUD button bar with 4 placeholder buttons | Buttons from the loadout, behaviours, charges |
| Caves at depth | ✅ | Falling past a battle depth loads Battle | Depth set by drill armor; boss in place of a cave |
| Core and boss | ❌ | — | 1.0 |
| Best-depth marker | ❌ | `RunState.DepthReached` is tracked | Marker in the world, saved best |

## Battle
| System | Status | What exists | What's missing |
|---|---|---|---|
| Cave generation | ✅ | Seeded cave, walkable floor, cleared spawn area; tested on 60 seeds | — |
| Camera and backdrop | ✅ | Edge/key pan, zoom, parallax silhouettes | — |
| Crew selection and move orders | ✅ | `RtsCommander`, `MinerUnit` | Crew from the loadout instead of placed in the scene |
| Building walls and turrets | ✅ | Ghost placement, mounts, build progress, resume | Build time and stats from item data |
| Health and damage | ❌ | `EnemyDef.Health`/`Damage` exist; attacks are TODOs | A health component for ship, crew, enemies, buildings |
| Enemy AI | 🟡 | Walkers, shooters, flyers approach and pick targets | Damage, death, spawn pacing over time (waves all spawn at once) |
| Turret firing | 🟡 | Tracks the nearest enemy | Shooting |
| Crew fighting | 🟡 | Moves into range, draws pistol | Shooting |
| Ship repair (the win condition) | ❌ | — | Repair timer scaled by crew repairing; battle ends when done |
| Losing the ship | ❌ | — | Ship HP 0 ends the run |
| Mineral piles from dead enemies | ❌ | — | Drop, crew collects |
| Sound cannon (cave mode) | ❌ | — | Slower, stronger |
| Battle items (spells, plasma wall, …) | ❌ | — | Behaviours |
| Matter Eater roster | 🟡 | Zombie, Shooter Zombie, Giant, Flyer, Swarmer | Renames (Gnawer, Spitter, Hulk, Stinger, Mite), Lobber, Stalker |

## Run cycle
| System | Status | What exists | What's missing |
|---|---|---|---|
| Battle → back to mining | ❌ | `RunState.AdvanceBattle` exists, never called | Return to Mining after the repair |
| Run end (break, fuel, Return Home) | ❌ | `PauseMenu` script exists but isn't in any scene | Endings with 25% / 15% / 0% loss, back to the hub |
| Cash out after a battle | ❌ | — | Prompt when a cave ends |
| Run summary screen | ❌ | — | — |
| Loading screens / transitions | ❌ | Scenes switch instantly. Scenes already build from code so a loading screen can cover generation and spawning | Loading screen driving `Build` over several frames, fade and wipe |

## Items
| System | Status | What exists | What's missing |
|---|---|---|---|
| Item data and behaviour registry | 🟡 | `ItemDef` with `behaviours`, `Item`, `ItemCatalog`, `ItemBehaviourRegistry` | No behaviour is registered yet |
| Charges / single use | ❌ | — | — |
| Miners Guild gear | 🟡 | Wall, turret base and turret prefabs | As items with stats |
| Dwarven, Elven, Lattice items | ❌ | — | 9 items, 18+ paths |

## Not started, later
Audio · ore modifiers in caves · crew ejectors · farming module · pirates · New Game+.
