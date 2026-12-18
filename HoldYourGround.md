# Hold Your Ground

Project rules for *Hold Your Ground*. The generic rules are in `CLAUDE.md` (sections: All projects, Unity); where this file is more specific, it wins.

A Unity 6000.7 (URP 2D) game in three phases: **Menu** (base, loadout, shop, planet select), **Mining** (a drill ship descending through procedurally generated rock), **Battle** (RTS defense in a cave while the ship is repaired). Almost all content (items, resources, planets, factions, enemies, battles, generation settings) is JSON so the game is moddable. Packages: Newtonsoft.Json, Cinemachine, the Input System, TextMesh Pro, uGUI.

## Namespaces
- Root namespace `HoldYourGround` maps to `Assets/_Game/Scripts/`.
- The project is on Unity 6000.7, so every file, `MonoBehaviour` files included, uses a file-scoped namespace.

## Scripts folders and assemblies
```
Scripts/
  Content/     JSON definitions, the ContentDatabase that loads them, and the runtime objects built from them
    Defs/      one file per JSON shape: ResourceDef, PlanetDef, ItemDef, FactionDef, EnemyDef, BattleDef, ...
    Runtime/   objects gameplay uses (Resource, Planet, ...) — built from Defs, never a Def itself
  Items/       the cross-phase item system: IItemBehaviour, the behaviour registry, one folder per behaviour family
  Core/        RunState (what carries between scenes), SceneFlow (typed scene loading), GameBootstrap
  Shared/      UI/ (DynamicButtonBar, ResourceSlider, InventoryGrid, DraggableItem), Utilities/, Extensions/
  Menu/        phase 1 — main menu, ship screen (shop, planet select, loadout), settings, pause
  Mining/      phase 2 — drill ship, chunked world generation, mining HUD
  Battle/      phase 3 — cave generation, RTS (selection, build placement, miner units), enemies, health/damage
  Editor/      sample JSON generators, prefab builders, the Preview Setup inspector
```
- Prefabs: `Prefabs/<Phase>/`, with `Prefabs/Menu/Ship/` for the ship screen.
- Assembly references, lowest first: `Content` → nothing · `Items` → Content · `Core` → Content, Items · `Shared` → nothing · `Menu`, `Mining`, `Battle` → Content, Items, Core, Shared · `Editor` → everything.
- Items live in their own folder, not under a phase, because an item can be bought in Menu, act in Mining, and be built in Battle.

## State and content
- `Core/RunState` carries between scenes: chosen planet, loadout, ship inventory, resources mined, current depth, battle index.
- `Content/ContentDatabase` holds the loaded JSON. `ContentDatabase.Load()` reads `Resources/Content/<Type>/*.json` (one subfolder per Def type, each file a JSON array), then `Application.streamingAssetsPath/Mods/<mod>/**`; later files override earlier ones by `id`.
- Cross-references that must resolve: `item.faction`, `planet.tiles[].resource`, `battle.enemies[].enemy`.
- Defs with runtime counterparts: `ResourceDef` → `Resource`, `PlanetDef` → `Planet`. Used as-is: `EnemyDef`, `BattleDef`, `GameSettingsDef`.
- `Resources/Tile/TilePalette/` holds the Tile assets resource JSON references by path; their textures live in `Art/Tiles/Sprites/`.
- Enemy frames: `Art/Sprites/Enemies/<Name>/<Clip>/`, read by `EnemyPrefabBuilder`. Structure frames: `Art/Sprites/Battle/<Name>/`, read by `StructurePrefabBuilder`.
- Scenes load through `Core/SceneFlow` with the `GameScene` enum.
- Every scene is an empty root whose controller builds it from prefabs in code (world, cave, enemies), never a scene laid out by hand. This is on purpose: generation and spawning stay under code's control so a loading screen can run on the main thread while it happens, and enemies can be brought in however the encounter wants. Keep heavy work out of `Awake`/`Start` on spawned objects for the same reason.
- Battle spawns every wave in `Build` for now; that hitch is accepted until the loading screen exists.

## Items
- An item is an `ItemDef` plus a list of behaviours: `"behaviours": [ { "type": "fuelTank", "capacity": 200 }, { "type": "turret", "range": 5 } ]`.
- Each behaviour `type` maps to one class implementing `IItemBehaviour` through the registry in `Items/`. Modders compose existing behaviours; a new behaviour is a new class, registered once.
- A behaviour declares which phases it takes part in. The phase asks the item for its behaviours; the item never knows about the phase.

## Input
- Bindings: `Settings/InputSystem_Actions.inputactions`. Input readers: `Mining/DrillInput`, `Battle/BattleInput`.

## Testing
- EditMode tests under `Assets/_Game/Tests/EditMode/`. Headless compile and test run: `tools/compile-check.ps1 -RunTests` (needs the editor closed on this project).
